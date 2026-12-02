using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Unit : MonoBehaviour
{
    protected int maxHP;
    protected int currentHP;

    protected int initiative;
    protected int damage;
    protected int defense;
    protected int critChance;
    protected int critDamage;

    protected Dictionary<Enums.StatTypes, object> statblock;
#pragma warning disable 0067
    public static event Action<Unit, int> SendDamage;
    //we ignore the warning since every child of this will use this event in "Attack"
#pragma warning restore 0067 

    public static event Action<Dictionary<Enums.StatTypes, object>> SendStats;


    public static event Action<Unit> UnitDied;

    protected virtual bool AlterUnitHealth(int amount)
    {
        if (amount > 0)
        {
            amount -= defense;
            if (amount <= 0) amount = 1;

            currentHP -= amount;
            if (currentHP <= 0)
            {
                Die();
                return true;
            }
            return false;
        }
        else
        {
            currentHP += amount;
            if (currentHP > maxHP) currentHP = maxHP;
            return false;
        }
    }

    protected abstract void Attack(Unit target);

    protected virtual void Die()
    {
        UnitDied?.Invoke(this);
        Destroy(this.gameObject);
    }

    protected abstract void StartTurn();

    protected virtual void SendStatblock()
    {
        statblock.Clear();
        statblock.Add(Enums.StatTypes.maxHP, maxHP);
        statblock.Add(Enums.StatTypes.currentHP, currentHP);
        SendStats?.Invoke(statblock);
    }

    protected virtual void CheckToReceiveDamage(Unit target, int amount)
    {
        if (target == this) AlterUnitHealth(amount);
    }
}

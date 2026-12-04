using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor.Build;
using TextMateSharp.Grammars;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine.Assertions.Must;
using Codice.CM.SEIDInfo;

public class Player : Unit
{
    [SerializeField] private float lifesteal;
    private int currentXP;
    private int xpToNextLevel;
    private int level;
    public static event Action<bool> PlayerTurnChanges;
    public static event Action GetBonusStats;

    public static event Action<Dictionary<Enums.StatTypes, object>> ReceiveStats;

    private Dictionary<Enums.StatTypes, object> receivedStatBuffs = new Dictionary<Enums.StatTypes, object>();
    private int answerAmount;


    protected override void OnEnable()
    {
        base.OnEnable();
        Player.ReceiveStats += ReceiveStatEvent;
    }
    protected override void Awake()
    {
        base.Awake();
        answerAmount = 0;
    }

    protected override bool AlterUnitHealth(int amount)
    {
        return base.AlterUnitHealth(amount);
    }

    protected override async void Attack(Unit target)
    {
        receivedStatBuffs.Clear();
        answerAmount = 0;

        await GetStats();
        foreach (var entry in receivedStatBuffs)
        {
            Debug.Log("Key: " + entry.Key);
            Debug.Log("Value: " + entry.Value);
        }

        int totalDamage = damage;
        foreach (KeyValuePair<Enums.StatTypes, object> entry in receivedStatBuffs)
        {
            if (entry.Key == Enums.StatTypes.damage)
            {
                totalDamage += (int)entry.Value;
                break;
            }
        }

        Unit.SendDamageEvent(target, totalDamage);
    }

    protected async Task GetStats()
    {
        GetBonusStats?.Invoke();
        int amountOfSends = GetBonusStats?.GetInvocationList().Length ?? 0;
        await WaitToReceiveStats(amountOfSends);
    }

    protected async Task WaitToReceiveStats(int amountOfAnswersNeeded)
    {
        int sleepAmount = 20;
        Func<bool> wait = () => answerAmount >= amountOfAnswersNeeded;
        while (!wait())
        {
            await Task.Delay(sleepAmount);
        }

    }

    protected override void StartTurn()
    {
        PlayerTurnChanges?.Invoke(true);
    }


    protected void ReceiveStatEvent(Dictionary<Enums.StatTypes, object> receivedStats)
    {
        foreach (KeyValuePair<Enums.StatTypes, object> pair in receivedStats)
        {
            if (receivedStatBuffs.ContainsKey(pair.Key))
            {

                if (pair.Value is int || pair.Value is int?)
                {
                    KeyValuePair<Enums.StatTypes, int> pairAsType = new KeyValuePair<Enums.StatTypes, int>(pair.Key, (int)pair.Value);
                    int? valueToChange = receivedStatBuffs[pair.Key] as int?;
                    valueToChange += pairAsType.Value;
                    receivedStatBuffs[pair.Key] = valueToChange;
                }
                else if (pair.Value is float || pair.Value is float?)
                {
                    KeyValuePair<Enums.StatTypes, float> pairAsType = new KeyValuePair<Enums.StatTypes, float>(pair.Key, (float)pair.Value);
                    float? valueToChange = receivedStatBuffs[pair.Key] as float?;
                    valueToChange += pairAsType.Value;
                    receivedStatBuffs[pair.Key] = valueToChange;
                }

            }
            else
            {
                receivedStatBuffs.Add(pair.Key, pair.Value);
            }
        }
        answerAmount++;

    }

    protected override void SendStatblock()
    {
        statblock.Clear();
        statblock.Add(Enums.StatTypes.maxHP, maxHP);
        statblock.Add(Enums.StatTypes.currentHP, currentHP);
        statblock.Add(Enums.StatTypes.critChance, critChance);
        statblock.Add(Enums.StatTypes.critDamage, critDamage);
        statblock.Add(Enums.StatTypes.damage, damage);
        statblock.Add(Enums.StatTypes.defense, defense);
        statblock.Add(Enums.StatTypes.initiative, initiative);
        statblock.Add(Enums.StatTypes.lifesteal, lifesteal);
        Unit.SendStatsEvent(statblock);
    }

    public static void SendStatEvent(Dictionary<Enums.StatTypes, object> receivedStats)
    {
        ReceiveStats?.Invoke(receivedStats);
    }
}

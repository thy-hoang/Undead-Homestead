/***************************************************************
*file: StatisticsManager.cs
*author: TJ. Vasquez
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program manages the player's statistics. It stores
*statistic values, increases statistics when requested, and notifies
*other objects when a statistic changes.
*
****************************************************************/

using UnityEngine;
using System.Collections.Generic;
using System;

public class StatisticsManager : MonoBehaviour
{
    //property: Instance
    //purpose: this property provides access to the single StatisticsManager instance
    public static StatisticsManager Instance { get; private set; }

    private Dictionary<string, int> statistics =
        new();

    public event Action<string, int> OnStatisticChanged;

    //function: Awake
    //purpose: this function ensures that only one StatisticsManager exists
    //and keeps the manager active when scenes change
    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    //function: Increment
    //purpose: this function increases the specified statistic by the requested amount
    //and notifies subscribers that the statistic has changed
    public void Increment(
        string statistic,
        int amount = 1)
    {
        if (!statistics.ContainsKey(statistic))
        {
            statistics[statistic] = 0;
        }

        statistics[statistic] += amount;

        OnStatisticChanged?.Invoke(
            statistic,
            statistics[statistic]
        );
    }

    //function: GetStatistic
    //purpose: this function returns the current value of the specified statistic
    public int GetStatistic(
        string statistic)
    {
        return statistics.GetValueOrDefault(
            statistic,
            0
        );
    }
}
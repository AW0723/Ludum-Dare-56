using System;
using System.Collections.Generic;
using TMPro;

public static class BehaviorTypes
{
    public enum MovementType
    {
        Idle,
        TowardsClosest,
        AwayClosest,
        ClockwiseClosest,
        CounterClockwiseClosest,
    }

    /// <summary>A fuzzy's color. The order matches FuzzyData.coloredSprites.</summary>
    public enum Signal
    {
        Black,
        Green,
        Red,
    }

    public static List<TMP_Dropdown.OptionData> GetDropdownOptions<T>() where T : Enum
    {
        var result = new List<TMP_Dropdown.OptionData>();
        foreach (string name in Enum.GetNames(typeof(T)))
        {
            result.Add(new TMP_Dropdown.OptionData(name));
        }
        return result;
    }

    public static Signal Next(this Signal signal)
    {
        int count = Enum.GetValues(typeof(Signal)).Length;
        return (Signal)(((int)signal + 1) % count);
    }
}

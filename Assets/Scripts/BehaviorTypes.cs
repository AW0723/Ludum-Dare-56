using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BehaviorTypes
{
    public enum MovementType
    {
        Idle,
        TowardsClosest,
        AwayClosest,
        ClockwiseClosest,
        CounterClockwiseClosest,
    }

    public enum Signal
    {
        White,
        Green,
        //Blue,
        Red,
        //Yellow,
    }

    public static List<TMP_Dropdown.OptionData> GetDropdownOptions<T>() where T : Enum
    {
        List<TMP_Dropdown.OptionData> result = new List<TMP_Dropdown.OptionData>();
        T[] arr = (T[])Enum.GetValues(typeof(T));
        foreach(var item in arr)
        {
            result.Add(new TMP_Dropdown.OptionData(item.ToString()));
        }
        return result;
    }
}

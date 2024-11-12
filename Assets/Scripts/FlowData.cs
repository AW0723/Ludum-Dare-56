using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowData<T>
{
    public Fuzzy fuzzy;
    public T data;

    public FlowData(Fuzzy f, T data)
    {
        fuzzy = f;
        this.data = data;
    }
}

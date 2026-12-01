using System;
using UnityEngine;

public class HoleAndMoleLoadProgressLog : IProgress<HoleAndMoleLoadProgress>
{
    public void Report(HoleAndMoleLoadProgress value) => Debug.Log($"Лунки и кроты: {value.Created}/{value.Total}. {value.Percent}%");
}

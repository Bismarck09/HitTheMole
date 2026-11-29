using System;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure
{
    public class ConfigsLoadProgressLog : IProgress<ConfigsLoadProgress>
    {
        public void Report(ConfigsLoadProgress value) => Debug.Log($"Конфиги: {value.Loaded}/{value.Total}");
    }
}

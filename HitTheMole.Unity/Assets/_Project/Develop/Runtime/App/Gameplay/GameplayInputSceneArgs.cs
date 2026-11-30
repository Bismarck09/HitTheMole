using _Project.Develop.Runtime.Infrastructure;
using UnityEngine;

namespace _Project.Develop.Runtime
{
    public class GameplayInputSceneArgs : IInputSceneArgs
    {
        public bool IsLoaded { get; set; }
        public int Level { get; }

        public GameplayInputSceneArgs(int level)
        {
            Level = level;
        }
    }
}

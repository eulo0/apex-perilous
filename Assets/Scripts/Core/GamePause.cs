using System.Collections.Generic;
using UnityEngine;

namespace EliteClone.Core
{
    /// <summary>
    /// Owns Time.timeScale. Anything that pauses the game (station menu, pause menu, map) requests
    /// a pause with itself as the key and releases it later; the game runs only when nobody holds one.
    /// </summary>
    public static class GamePause
    {
        private static readonly HashSet<object> holders = new HashSet<object>();

        public static bool IsPaused => holders.Count > 0;

        public static void Request(object holder)
        {
            holders.Add(holder);
            Apply();
        }

        public static void Release(object holder)
        {
            holders.Remove(holder);
            Apply();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnLoad()
        {
            holders.Clear();
            Time.timeScale = 1f;
        }

        private static void Apply() => Time.timeScale = holders.Count > 0 ? 0f : 1f;
    }
}

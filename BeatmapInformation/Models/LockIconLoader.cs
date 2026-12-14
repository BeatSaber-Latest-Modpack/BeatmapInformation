using BeatSaberMarkupLanguage;
using System;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;

namespace BeatmapInformation.Models
{
    internal class LockIconLoader
    {
        public const string LOCK_PATH = "BeatmapInformation.Icon.lock.png";
        public const string UNLOCK_PATH = "BeatmapInformation.Icon.unlock.png";

        private static Task<Sprite> s_lock;
        private static Task<Sprite> s_unLock;

        public static Task<Sprite> GetLockAsync()
        {
            if (s_lock == null) {
                s_lock = LoadIconAsync(LOCK_PATH);
            }
            return s_lock;
        }

        public static Task<Sprite> GetUnLockAsync()
        {
            if (s_unLock == null) {
                s_unLock = LoadIconAsync(UNLOCK_PATH);
            }
            return s_unLock;
        }

        private static async Task<Sprite> LoadIconAsync(string path)
        {
            try {
                var asm = Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream(path)) {
                    var data = new byte[stream.Length];
                    stream.Read(data, 0, data.Length);
                    return await Utilities.LoadSpriteAsync(data, 100f);
                }
            }
            catch (Exception e) {
                Plugin.Log.Error(e);
                return null;
            }
        }
    }
}

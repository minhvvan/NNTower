using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Utils
{
    public static class DataLoader
    {
        private static Dictionary<string, object> _cache = new ();
    
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Initialize()
        {
            Application.quitting += ReleaseAll;
        }
        
        public static async UniTask<T> LoadSO<T>(string path) where T : ScriptableObject
        {
            if (_cache.TryGetValue(path, out var cached))
            {
                return cached as T;
            }
        
            var result = await Addressables.LoadAssetAsync<T>(path);
            if (result != null)
            {
                _cache[path] = result;
            }
        
            return result;
        }
        
        // 일괄 해제
        public static void ReleaseAll()
        {
            foreach (var asset in _cache.Values)
            {
                if (asset != null)
                {
                    Addressables.Release(asset);
                }
            }
            _cache.Clear();
        }
    
        // 특정 에셋만 해제
        public static void Release(string path)
        {
            if (_cache.TryGetValue(path, out var asset))
            {
                Addressables.Release(asset);
                _cache.Remove(path);
            }
        }
    }
}
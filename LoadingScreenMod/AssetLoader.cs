using System.Collections.Generic;
using UnityEngine;

namespace LoadingScreenMod
{
    public static class AssetLoader
    {
        // アセットのチェックサムをキーとして、ロード済みのアセットをキャッシュする辞書
        private static readonly Dictionary<string, Texture> TextureCache = new Dictionary<string, Texture>();
        private static readonly Dictionary<string, Mesh> MeshCache = new Dictionary<string, Mesh>();
        private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

        /// <summary>
        /// アセットの型に基づいて、キャッシュからの取得を試みます。
        /// </summary>
        /// <typeparam name="T">アセットの型 (Texture, Mesh, Material)</typeparam>
        /// <param name="checksum">アセットのチェックサム</param>
        /// <param name="asset">見つかったアセット</param>
        /// <returns>キャッシュ内にアセットが見つかった場合は true</returns>
        public static bool TryGetFromCache<T>(string checksum, out T asset) where T : Object
        {
            asset = null;
            if (string.IsNullOrEmpty(checksum)) return false;

            if (typeof(T) == typeof(Texture))
            {
                if (TextureCache.TryGetValue(checksum, out var tex))
                {
                    asset = tex as T;
                    return true;
                }
            }
            else if (typeof(T) == typeof(Mesh))
            {
                if (MeshCache.TryGetValue(checksum, out var mesh))
                {
                    asset = mesh as T;
                    return true;
                }
            }
            else if (typeof(T) == typeof(Material))
            {
                if (MaterialCache.TryGetValue(checksum, out var mat))
                {
                    asset = mat as T;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 新しくロードされたアセットをキャッシュに追加します。
        /// </summary>
        /// <typeparam name="T">アセットの型</typeparam>
        /// <param name="checksum">アセットのチェックサム</param>
        /// <param name="asset">ロードされたアセット</param>
        public static void AddToCache<T>(string checksum, T asset) where T : Object
        {
            if (string.IsNullOrEmpty(checksum) || asset == null) return;

            if (asset is Texture texture)
            {
                if (!TextureCache.ContainsKey(checksum))
                {
                    TextureCache.Add(checksum, texture);
                }
            }
            else if (asset is Mesh mesh)
            {
                if (!MeshCache.ContainsKey(checksum))
                {
                    MeshCache.Add(checksum, mesh);
                }
            }
            else if (asset is Material material)
            {
                if (!MaterialCache.ContainsKey(checksum))
                {
                    MaterialCache.Add(checksum, material);
                }
            }
        }

        /// <summary>
        /// キャッシュをクリアします。
        /// </summary>
        public static void ClearCache()
        {
            TextureCache.Clear();
            MeshCache.Clear();
            MaterialCache.Clear();
        }
    }
}

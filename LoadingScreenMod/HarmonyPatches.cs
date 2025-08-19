using System;
using System.Reflection;
using ColossalFramework.Packaging;
using HarmonyLib;
using UnityEngine;

namespace LoadingScreenMod
{
    public static class HarmonyPatches
    {
        private const string HarmonyId = "com.jules.loadingscreenmod";
        private static Harmony _harmony;

        public static void Enable()
        {
            if (_harmony == null)
            {
                _harmony = new Harmony(HarmonyId);
            }

            // ゲームのアセットロードメソッドにパッチを適用
            _harmony.PatchAll(Assembly.GetExecutingAssembly());

            // 新しいロードが始まる前にキャッシュをクリア
            AssetLoader.ClearCache();
        }

        public static void Disable()
        {
            _harmony?.UnpatchAll(HarmonyId);
            // MOD無効化時にキャッシュをクリア
            AssetLoader.ClearCache();
        }
    }

    /// <summary>
    /// Package.Asset.Load<T>() メソッドをターゲットにパッチを適用します。
    /// これがアセットロードの中心的なメソッドです。
    /// </summary>
    [HarmonyPatch(typeof(Package.Asset))]
    [HarmonyPatch("Load", new Type[] { })]
    public static class AssetLoadPatch
    {
        /// <summary>
        /// これはオリジナルのLoadメソッドが呼ばれる「前」に実行されます。
        /// </summary>
        /// <param name="__instance">Package.Assetのインスタンス</param>
        /// <param name="__result">オリジナルのメソッドの返り値（ここで設定するとオリジナルは実行されない）</param>
        /// <param name="___m_Checksum">Package.Assetのプライベートフィールドm_Checksum</param>
        /// <returns>
        /// falseを返すと、オリジナルのLoadメソッドはスキップされる。
        /// trueを返すと、オリジナルのLoadメソッドが通常通り実行される。
        /// </returns>
        [HarmonyPrefix]
        public static bool Prefix<T>(object __instance, ref T __result, ref string ___m_Checksum) where T : UnityEngine.Object
        {
            // チェックサムがない、または主要なアセットタイプでない場合は、通常通りロード
            if (string.IsNullOrEmpty(___m_Checksum) || !(typeof(T) == typeof(Texture) || typeof(T) == typeof(Mesh) || typeof(T) == typeof(Material)))
            {
                return true; // オリジナルメソッドを実行
            }

            // キャッシュからアセットの取得を試みる
            if (AssetLoader.TryGetFromCache<T>(___m_Checksum, out var cachedAsset))
            {
                // キャッシュが見つかった場合
                __result = cachedAsset;
                return false; // オリジナルメソッドをスキップ
            }

            return true; // キャッシュがなかったので、オリジナルメソッドを実行
        }

        /// <summary>
        /// これはオリジナルのLoadメソッドが呼ばれた「後」に実行されます。
        /// Prefixがtrueを返した場合のみ実行されます。
        /// </summary>
        /// <param name="__result">オリジナルのメソッドの返り値</param>
        /// <param name="___m_Checksum">Package.Assetのプライベートフィールドm_Checksum</param>
        [HarmonyPostfix]
        public static void Postfix<T>(ref T __result, ref string ___m_Checksum) where T : UnityEngine.Object
        {
            // チェックサムがない、またはロードに失敗した場合は何もしない
            if (string.IsNullOrEmpty(___m_Checksum) || __result == null)
            {
                return;
            }

            // 新しくロードされたアセットをキャッシュに追加
            AssetLoader.AddToCache<T>(___m_Checksum, __result);
        }
    }
}

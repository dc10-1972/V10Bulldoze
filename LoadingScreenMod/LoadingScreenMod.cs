using ICities;

namespace LoadingScreenMod
{
    public class LoadingScreenMod : IUserMod
    {
        public string Name => "Loading Screen Mod (Jules Edition)";
        public string Description => "Speeds up loading times by sharing duplicate assets.";

        public void OnEnabled()
        {
            // Harmonyパッチを有効化
            HarmonyPatches.Enable();
        }

        public void OnDisabled()
        {
            // Harmonyパッチを無効化
            HarmonyPatches.Disable();
        }
    }
}

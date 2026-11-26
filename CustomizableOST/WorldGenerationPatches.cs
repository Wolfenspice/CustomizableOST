using HarmonyLib;

namespace Wolfenspice.CustomizableOST {
    internal static class WorldGenerationPatches {

        /// <summary>
        /// Patches WorldGeneration.FinishWorldGeneration.
        /// </summary>
        [HarmonyPatch(typeof(WorldGeneration), nameof(WorldGeneration.FinishWorldGeneration))]
        internal static class FinishWorldGenerationPatch {
            /// <summary>
            /// Patches WorldGeneration.FinishWorldGeneration.
            /// </summary>
            [HarmonyPrefix]
            private static void Prefix() {
                ReplacementManager.SetLayerSelection();
            }
        }
    }
}

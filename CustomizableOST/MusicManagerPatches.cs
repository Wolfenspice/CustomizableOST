// Copyright(C) 2026
// 
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
// 
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.

using HarmonyLib;
using UnityEngine;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Defines patches for methods in MusicManager.
    /// </summary>
    internal static class MusicManagerPatches {
        /// <summary>
        /// Patches MusicManager.Start.
        /// </summary>
        [HarmonyPatch(typeof(MusicManager), nameof(MusicManager.Start))]
        internal static class StartPatch {
            /// <summary>
            /// Patches MusicManager.Start.
            /// </summary>
            /// <param name="__instance">The MusicManager instance.</param>
            [HarmonyPostfix]
            private static void Postfix(MusicManager __instance) {
                Logger.LogInfo($"Music manager start called. Current layer is {WorldGeneration.world.biomeDepth}.");
                ReplacementManager.SetMusicManagerInstance(__instance);
                ReplacementManager.SetLayerSelection();
            }
        }

        /// <summary>
        /// Patches MusicManager.Update.
        /// </summary>
        [HarmonyPatch(typeof(MusicManager), nameof(MusicManager.Update))]
        internal static class UpdatePatch {
            /// <summary>
            /// Patches MusicManager.Update.
            /// </summary>
            /// <param name="__instance">The MusicManager instance.</param>
            [HarmonyPrefix]
            private static void Prefix() {
                TimeKeeper.AddDelta(Time.unscaledDeltaTime);
            }
        }
    }
}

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

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Defines patches for methods in PreRunScript.
    /// </summary>
    internal static class PreRunScriptPatches {
        /// <summary>
        /// Patches PreRunScript.Start.
        /// </summary>
        [HarmonyPatch(typeof(PreRunScript), nameof(PreRunScript.Start))]
        internal static class StartPatch {
            /// <summary>
            /// Patches PreRunScript.Start.
            /// </summary>
            /// <param name="__instance">The PreRunScript instance.</param>
            [HarmonyPrefix]
            private static void Prefix(PreRunScript __instance) {
                ReplacementManager.ReplaceMainMenu(__instance);
            }
        }
    }
}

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
#pragma warning disable IDE0300, IDE0060, S3878 //The use of new System.Type[] { } is necessary to disambiguate method overloads.
    /// <summary>
    /// Contains patches for methods on <see cref="AudioSource"/>.
    /// </summary>
    internal static class AudioSourcePatches {

        /// <summary>
        /// Patches AudioSource.Play.
        /// </summary>
        [HarmonyPatch(typeof(AudioSource), nameof(AudioSource.Play), new System.Type[] { })] // NOSONAR S3878 : The use of new System.Type[] { } is necessary to disambiguate the method overload.
        public static class PlayPatch {
            /// <summary>
            /// Patches AudioSource.Play.
            /// </summary>
            /// <param name="__instance">The AudioSource instance.</param>
            [HarmonyPrefix]
            public static void Prefix(AudioSource __instance) {
                ReplacementManager.OnPlay(__instance, TimeKeeper.Current);
            }
        }

        /// <summary>
        /// Patches AudioSource.PlayOneShot.
        /// </summary>
        [HarmonyPatch(typeof(AudioSource), nameof(AudioSource.PlayOneShot), new System.Type[] { typeof(AudioClip) })] // NOSONAR S3878 : The use of new System.Type[] { } is necessary to disambiguate the method overload.
        public static class PlayOneShotPatch {
            /// <summary>
            /// Patches AudioSource.PlayOneShot.
            /// </summary>
            /// <param name="__instance">The AudioSource instance.</param>
            [HarmonyPrefix]
            public static void Prefix(AudioSource __instance, ref AudioClip clip) {
                ReplacementManager.OnPlayOneShot(ref clip, TimeKeeper.Current);
            }
        }

        /// <summary>
        /// Patches AudioSource.Pause.
        /// </summary>
        [HarmonyPatch(typeof(AudioSource), nameof(AudioSource.Pause), new System.Type[] { })] // NOSONAR S3878 : The use of new System.Type[] { } is necessary to disambiguate the method overload.
        public static class PausePatch {
            /// <summary>
            /// Patches AudioSource.Pause.
            /// </summary>
            /// <param name="__instance">The AudioSource instance.</param>
            [HarmonyPrefix]
            public static void Prefix(AudioSource __instance) {
                ReplacementManager.OnPause(__instance, TimeKeeper.Current);
            }
        }

        /// <summary>
        /// Patches AudioSource.Stop.
        /// </summary>
        [HarmonyPatch(typeof(AudioSource), nameof(AudioSource.Stop), new System.Type[] { })] // NOSONAR S3878 : The use of new System.Type[] { } is necessary to disambiguate the method overload.
        public static class StopPatch {
            /// <summary>
            /// Patches AudioSource.Stop.
            /// </summary>
            /// <param name="__instance">The AudioSource instance.</param>
            [HarmonyPrefix]
            public static void Prefix(AudioSource __instance) {
                ReplacementManager.OnStop(__instance, TimeKeeper.Current);
            }
        }
    }
#pragma warning restore
}

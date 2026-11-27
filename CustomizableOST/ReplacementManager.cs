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

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Manages the state of music replacements.
    /// </summary>
    internal static class ReplacementManager {

        /// <summary>
        /// The total <see cref="MusicSelection"/> for the current layer.
        /// </summary>
        private static MusicSelection? selection = null;

        /// <summary>
        /// The <see cref="MusicManagerOriginals"/> storing the original game tracks.
        /// </summary>
        private static MusicManagerOriginals? musicManagerOriginals = null;

        /// <summary>
        /// The original main menu tracks.
        /// </summary>
        private static List<AudioClip>? menuOriginals = null;

        private static readonly Dictionary<string, MusicContext> oneShots = new(){
            { "thornbackDefeat", MusicContext.ThornbackDefeat },
            { "levelup", MusicContext.LevelUp }
        };

        /// <summary>
        /// The directory of .../Casualties Unknown/BepInEx/config/CustomizableOST.
        /// </summary>
        private static DirectoryInfo? configRoot = null;

        /// <summary>
        /// The current layer.
        /// </summary>
        private static Layer? layer = null;

        /// <summary>
        /// The <see cref="MusicManager"/> for which track replacements are made.
        /// </summary>
        private static MusicManager? musicManager = null;

        /// <summary>
        /// Replaces a clip on the <see cref="MusicManager"/> for the given <see cref="MusicContext"/>.
        /// </summary>
        /// <param name="context">The <see cref="MusicContext"/> describing the music context for the replacement.</param>
        private static void ReplaceClip(MusicContext context, ReplacementClip replacementClip) {
            if (musicManager != null && selection != null && layer != null && replacementClip != null && replacementClip.Clip != null) {
                int droneSourceIndex = (int)context;
                Logger.LogInfo($"Replacing clip for {context} with {replacementClip.Clip.name} (drone source {droneSourceIndex}).");
                if (context == MusicContext.Dying) {
                    musicManager.dyingClip = replacementClip.Clip;
                }
                else if (context == MusicContext.Dead) {
                    musicManager.deadClip = replacementClip.Clip;
                }
                else if (droneSourceIndex > 0 && droneSourceIndex < musicManager.droneSources.Count) {
                    musicManager.droneSources[droneSourceIndex].clip = replacementClip.Clip;
                }
            }
        }

        /// <summary>
        /// Listener method for when any audio clip is played. Used to determine if a different clip from the pool of clips
        /// for the context should be played.
        /// </summary>
        /// <param name="source">The <see cref="AudioSource"/> on which Play() was invoked.</param>
        /// <param name="currentTime">The current game time in seconds.</param>
        public static void OnPlay(AudioSource source, double currentTime) {
            if (source.clip != null) {
                ReplacementClip? clip = selection?.TryGetClip(source.clip.name);
                if (clip != null && layer != null) {
                    Logger.LogDebug($"Playing audio clip: {clip.ResolvedPath}");
                    clip.LastPlayedTime = currentTime;
                    if (currentTime < clip.LastPausedTime) {
                        // Roll-over occurred.
                        clip.LastPausedTime = currentTime;
                    }
                    if (currentTime < clip.LastStoppedTime) {
                        // Roll-over occurred.
                        clip.LastStoppedTime = currentTime;
                    }
                    // Whenever a clip is played, determine if it should be replaced by a different clip from the same context.
                    ReplacementClip? replacementClip = selection?.GetReplacement(layer.Value, clip.Context, currentTime);
                    if (replacementClip != null) {
                        ReplaceClip(clip.Context, replacementClip);
                    }
                }
            }
        }

        /// <summary>
        /// Listener method for when a one-shot audio clip is played. Used to determine if a different clip from
        /// the pool of clips for the context should be played.
        /// </summary>
        /// <param name="clip">The <see cref="AudioClip"/> associated with the PlayOneShot() invocation.</param>
        /// <param name="currentTime">The current game time in seconds.</param>
        public static void OnPlayOneShot(ref AudioClip clip, double currentTime) {
            string clipName = clip.name;
            MusicContext? context = oneShots
                .Where(clipNameAndContext => clipName.Contains(clipNameAndContext.Key))
                .Select(clipNameAndContext => (MusicContext?)clipNameAndContext.Value)
                .FirstOrDefault();
            if (context.HasValue && selection != null && layer.HasValue) {
                ReplacementClip? replacementClip = selection.GetReplacement(layer.Value, context.Value, currentTime);
                if (replacementClip != null && replacementClip.Clip != null) {
                    clip = replacementClip.Clip;
                }
            }
        }

        /// <summary>
        /// Listener method for when any audio clip is paused.
        /// </summary>
        /// <param name="source">The <see cref="AudioSource"/> on which Pause() was invoked.</param>
        /// <param name="currentTime">The current game time in seconds.</param>
        public static void OnPause(AudioSource source, double currentTime) {
            if (source.clip != null) {
                ReplacementClip? clip = selection?.TryGetClip(source.clip.name);
                if (clip != null) {
                    Logger.LogDebug($"Pausing audio clip: {clip.ResolvedPath}");
                    clip.LastPausedTime = currentTime;
                }
            }
        }

        /// <summary>
        /// Listener method for when any audio clip is stopped.
        /// </summary>
        /// <param name="source">The <see cref="AudioSource"/> on which Stop() was invoked.</param>
        /// <param name="currentTime">The current game time in seconds.</param>
        public static void OnStop(AudioSource source, double currentTime) {
            if (source.clip != null) {
                ReplacementClip? clip = selection?.TryGetClip(source.clip.name);
                if (clip != null) {
                    Logger.LogDebug($"Stopping audio clip: {clip.ResolvedPath}");
                    clip.LastStoppedTime = currentTime;
                }
            }
        }

        /// <summary>
        /// Initializes the static <see cref="ReplacementManager"/>. Must be called before any patches are applied.
        /// </summary>
        /// <param name="root">The directory of .../Casualties Unknown/BepInEx/config/CustomizableOST.</param>
        public static void Initialize(DirectoryInfo root) {
            configRoot = root;
            selection = new MusicSelection(configRoot);
        }

        /// <summary>
        /// Sets the MusicManager instance.
        /// </summary>
        /// <param name="__instance">The <see cref="MusicManager"/> for which clip replacements will be made.</param>
        public static void SetMusicManagerInstance(MusicManager __instance) {
            musicManager = __instance;
            musicManagerOriginals = new MusicManagerOriginals(musicManager);
        }

        public static void ReplaceMainMenu(PreRunScript __instance) {
            if (selection != null && selection.MainMenuSelection.Any()) {
                menuOriginals = [.. __instance.menuSongs];
                __instance.menuSongs = [.. selection.MainMenuSelection];
            }
        }

        public static void RestoreMainMenu(PreRunScript __instance) {
            if (menuOriginals != null) {
                __instance.menuSongs = [.. menuOriginals];
                menuOriginals = null;
            }
        }

        /// <summary>
        /// Sets the current layer and loads initial clip replacements.
        /// </summary>
        public static void SetLayerSelection() {
            if (configRoot == null) {
                Logger.LogError("Config root is not initialized. Cannot load replacements.");
                return;
            }
            if (musicManager == null) {
                Logger.LogError("MusicManager instance is not initialized. Cannot load replacements.");
                return;
            }
            int biomeIndex = WorldGeneration.world.biomeDepth;
            Layer currentLayer = (Layer)biomeIndex;
            if (WorldGeneration.world.biomeOverride == WorldGeneration.OverrideSceneType.Tutorial) {
                currentLayer = Layer.Tutorial;
                biomeIndex = 0;
            }
            if (!Enum.IsDefined(typeof(Layer), currentLayer)) {
                Logger.LogWarning($"Unrecognized/unsupported biome layer value {biomeIndex}.");
                layer = null;
                musicManagerOriginals?.RestoreOriginals(musicManager);
                return;
            }
            // If the current layer has changed, update the selection and load the initial track replacements for the new layer.
            if (layer == null || layer != currentLayer) {
                Logger.LogInfo($"Loading replacements for '{currentLayer}' layer.");
                musicManagerOriginals?.RestoreOriginals(musicManager);
                layer = currentLayer;
                // Upon loading a new layer selection, load the initial track replacements.
                foreach (MusicContext context in Enum.GetValues(typeof(MusicContext))) {
                    ReplacementClip? replacementClip = selection?.GetReplacement(layer.Value, context);
                    if (replacementClip != null) {
                        ReplaceClip(context, replacementClip);
                    }
                }
                // Set the selection of biome music.
                var environmentReplacements = selection?.Clips[currentLayer][MusicContext.Environment];
                if (environmentReplacements != null && environmentReplacements.Any()) {
                    Logger.LogInfo($"Replacing environment music for '{currentLayer}' layer.");
                    musicManager.biomeMusic[biomeIndex].songs = [.. environmentReplacements.Select(replacement => replacement.Clip)];
                }
            }
        }
    }
}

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
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Represents a selection of tracks for a particular type of context (combat, drones, menus, layer environment, etc.)
    /// and for a particular layer. Used to only maintain the overall music selection for a layer while the layer is active
    /// instead of loading all tracks for all layers simultaneously.
    /// </summary>
    internal class MusicSelection {
        /// <summary>
        /// Tracks the last played song to prevent back-to-back repeats.
        /// </summary>
#pragma warning disable IDE0028 // Collection initialization cannot be simplified here. The factory function is a required parameter.
        private readonly DefaultDictionary<Layer, DefaultDictionary<MusicContext, ReplacementClip<MusicContext>?>> lastPlayedClips = new(
            () => new(() => null)
        );
#pragma warning restore

        /// <summary>
        /// Maintains available replacement clips for each music context.
        /// </summary>
        private readonly DefaultDictionary<Layer, DefaultDictionary<MusicContext, List<ReplacementClip<MusicContext>>>> clips = [];

        /// <summary>
        /// Maintains available replacement clips for the Crimson Ascent.
        /// </summary>
        private readonly DefaultDictionary<AscentContext, List<ReplacementClip<AscentContext>>> ascentClips = [];

        /// <summary>
        /// Maintains available replacement clips for the Escape sequence.
        /// </summary>
        private readonly DefaultDictionary<EscapeContext, List<ReplacementClip<EscapeContext>>> escapeClips = [];

        /// <summary>
        /// The available replacement clips for the main menu music.
        /// </summary>
        private readonly List<AudioClip> mainMenu = [];

        /// <summary>
        /// Maintains available replacement clips as a map for more efficient lookup during audio event callbacks.
        /// </summary>
        private readonly Dictionary<string, ReplacementClip<MusicContext>> clipsSet;

        /// <summary>
        /// The available replacement clips for each layer and context.
        /// </summary>
        public IReadOnlyDictionary<Layer, IReadOnlyDictionary<MusicContext, IReadOnlyList<ReplacementClip<MusicContext>>>> Clips { get; }

        /// <summary>
        /// The available Crimson Ascent replacement clips.
        /// </summary>
        public IReadOnlyDictionary<AscentContext, IReadOnlyList<ReplacementClip<AscentContext>>> AscentClips { get; }

        /// <summary>
        /// The available Escape sequence replacement clips.
        /// </summary>
        public IReadOnlyDictionary<EscapeContext, IReadOnlyList<ReplacementClip<EscapeContext>>> EscapeClips { get; }

        /// <summary>
        /// The available replacement clips for the main menu music.
        /// </summary>
        public IReadOnlyList<AudioClip> MainMenuSelection => mainMenu;

        /// <summary>
        /// Defines the time intervals within which a track for a particular context will be repeated instead of selecting
        /// a new track. Used to prevent cycling between tracks awkwardly if the context is triggered in succession.
        /// </summary>
        private static readonly DefaultDictionary<MusicContext, double> RepeatIntervals = new(){
            {MusicContext.Pain, 30.0},
            {MusicContext.CriticalCondition, 60.0},
            {MusicContext.OutOfBreath, 30.0},
            {MusicContext.Exhausted, 60.0},
            {MusicContext.Radiation, 60.0},
            {MusicContext.CrawlerCombat, 60.0},
            {MusicContext.Despair, 60.0},
            {MusicContext.HostileEncounter, 60.0},
            {MusicContext.Drowning, 60.0},
            {MusicContext.TickCombat, 60.0},
            {MusicContext.ThornbackPhaseOne, 300.0},
            {MusicContext.SnowCombat, 60.0},
            {MusicContext.HostileSurvivor, 60.0},
            {MusicContext.Earthquake, 60.0},
            {MusicContext.RadLine, 120.0},
            {MusicContext.ThornbackPhaseTwo, 300.0},
            {MusicContext.TraderMenu, 120.0},
            {MusicContext.TutorialCombat, 60.0},
            {MusicContext.ParanormalCombat, 60.0},
            {MusicContext.LaserDroneCombat, 60.0},
            {MusicContext.Dying, 60.0},
            {MusicContext.Dead, 10.0},
            {MusicContext.LastStand, 60.0},
        };

        /// <summary>
        /// Logs track discoveries to indicate which tracks were loaded from various sources.
        /// </summary>
        /// <param name="tracks">Tracks to log.</param>
        private static void LogTrackDiscoveries<T>(IEnumerable<ReplacementClip<T>> tracks) where T : Enum {
            foreach (var track in tracks) {
                Logger.LogInfo(track.ResolvedPath);
            }
        }

        /// <summary>
        /// Logs track discoveries to indicate which tracks were loaded from various sources.
        /// </summary>
        /// <param name="tracks">Tracks to log.</param>
        private static void LogTrackDiscoveries(IEnumerable<AudioClip> tracks) {
            foreach (var track in tracks) {
                Logger.LogInfo(track.name);
            }
        }

        /// <summary>
        /// Gets the tracks of the specified context from the specified directory.
        /// </summary>
        /// <param name="configRoot">The directory of .../Casualties Unknown/BepInEx/config/CustomizableOST.</param>
        /// <param name="directory">The directory from which to get tracks.</param>
        /// <param name="context">The context associated with the tracks to load.</param>
        /// <param name="repeatInterval">The repeat interval associated with the context.</param>
        /// <returns></returns>
        private static IEnumerable<ReplacementClip<T>> GetTracks<T>(
            DirectoryInfo configRoot,
            DirectoryInfo directory,
            T context,
            double repeatInterval
        ) where T : Enum {
            var tracks = Enumerable.Empty<ReplacementClip<T>>();
            if (directory.Exists) {
                tracks = directory
                .GetFiles()
                .WhereSupported()
                .Select(file => new ReplacementClip<T>(configRoot.FullName, file.FullName, context, repeatInterval));
                LogTrackDiscoveries(tracks);
            }
            return tracks;
        }

        private void LoadMainMenuTracks(DirectoryInfo configRoot, string musicMod) {
            var mainMenuDirectory = new DirectoryInfo(Path.Combine(musicMod, "MainMenu"));
            if (mainMenuDirectory.Exists) {
                var mainMenuTracks = mainMenuDirectory
                    .GetFiles()
                    .WhereSupported()
                    .Select(file => ClipLoader.LoadClip(file.FullName, file.FullName.Remove(0, configRoot.FullName.Length + 1)))
                    .OfType<AudioClip>();
                mainMenu.AddRange(mainMenuTracks);
                LogTrackDiscoveries(mainMenuTracks);
            }
        }

        /// <summary>
        /// Constructs a <see cref="MusicSelection"/>.
        /// </summary>
        /// <param name="configRoot">The directory of .../Casualties Unknown/BepInEx/config/CustomizableOST.</param>
        /// <param name="unawareAsFallback">
        /// Indicates whether layer-unaware clips should only be used as a fallback or if they should be added to the overall pool.
        /// </param>
        public MusicSelection(DirectoryInfo configRoot, bool unawareAsFallback = true) {
            Logger.LogInfo("Discovered the following tracks:");
            foreach (string musicMod in configRoot.GetDirectories().Select(musicMod => musicMod.FullName)) {
                foreach (MusicContext context in Enum.GetValues(typeof(MusicContext))) {
                    var repeatInterval = RepeatIntervals[context];
                    var contextDir = new DirectoryInfo(Path.Combine(musicMod, context.ToString()));
                    var contextTracks = GetTracks(configRoot, contextDir, context, repeatInterval);
                    foreach (Layer layer in Enum.GetValues(typeof(Layer))) {
                        var layerOverrides = new DirectoryInfo(Path.Combine(musicMod, "LayerOverrides", layer.ToString(), context.ToString()));
                        var layerTracks = GetTracks(configRoot, layerOverrides, context, repeatInterval);
                        if (!unawareAsFallback || !layerTracks.Any()) {
                            clips[layer][context].AddRange(contextTracks);
                        }
                        clips[layer][context].AddRange(layerTracks);
                    }
                }
                foreach (AscentContext context in Enum.GetValues(typeof(AscentContext))) {
                    var contextDir = new DirectoryInfo(Path.Combine(musicMod, context.ToString()));
                    ascentClips[context].AddRange(GetTracks(configRoot, contextDir, context, 0.0f));
                }
                foreach (EscapeContext context in Enum.GetValues(typeof(EscapeContext))) {
                    var contextDir = new DirectoryInfo(Path.Combine(musicMod, context.ToString()));
                    escapeClips[context].AddRange(GetTracks(configRoot, contextDir, context, 0.0f));
                }
                LoadMainMenuTracks(configRoot, musicMod);
            }
            clipsSet = clips.Values
                .SelectMany(keyValuePairs => keyValuePairs) //{Context : List<ReplacementClip>}
                .SelectMany(keyValuePair => keyValuePair.Value) //List<ReplacementClip>
                .GroupBy(x => x.ResolvedPath)
                .ToDictionary(group => group.Key, group => group.First()); //{ClipName (i.e. short path) : ReplacementClip}

            Clips = new ReadOnlyDictionary<Layer, IReadOnlyDictionary<MusicContext, IReadOnlyList<ReplacementClip<MusicContext>>>>(
                clips.ToDictionary(
                    layer => layer.Key,
                    layer => (IReadOnlyDictionary<MusicContext, IReadOnlyList<ReplacementClip<MusicContext>>>)new ReadOnlyDictionary<MusicContext, IReadOnlyList<ReplacementClip<MusicContext>>>(
                        layer.Value.ToDictionary(
                            context => context.Key,
                            context => (IReadOnlyList<ReplacementClip<MusicContext>>)context.Value.AsReadOnly()
                        )
                    )
                )
            );

            AscentClips = new ReadOnlyDictionary<AscentContext, IReadOnlyList<ReplacementClip<AscentContext>>>(
                ascentClips.ToDictionary(
                    context => context.Key,
                    context => (IReadOnlyList<ReplacementClip<AscentContext>>)context.Value.AsReadOnly()
                )
            );

            EscapeClips = new ReadOnlyDictionary<EscapeContext, IReadOnlyList<ReplacementClip<EscapeContext>>>(
                escapeClips.ToDictionary(
                    context => context.Key,
                    context => (IReadOnlyList<ReplacementClip<EscapeContext>>)context.Value.AsReadOnly()
                )
            );
        }

        /// <summary>
        /// Gets the next track to play for the layer and context if replacements are available.
        /// </summary>
        /// <param name="context">The context of the next track.</param>
        /// <param name="allowRepeats">True if repeats should be allowed in the random selection, false if repeats are not allowed.</param>
        /// <returns>The next track to play, or null if no replacements are available.</returns>
        public ReplacementClip<MusicContext>? GetReplacement(Layer layer, MusicContext context, double? currentTime = null, bool allowRepeats = false) {
            var contextClips = clips[layer][context];
            var lastClip = lastPlayedClips[layer][context];
            if (contextClips != null && contextClips.Count > 0) {
                if (lastClip != null) {
                    double lastInaudibleTime = Math.Max(lastClip.LastPausedTime, lastClip.LastStoppedTime);
                    if (Math.Abs(lastInaudibleTime) < 1e-6 ||
                        (lastClip.RepeatInterval > 0.0f &&
                         currentTime > lastInaudibleTime &&
                         currentTime - lastInaudibleTime < lastClip.RepeatInterval)
                    ) {
                        return lastClip;
                    }
                }
                ReplacementClip<MusicContext>? clip;
                do {
                    clip = contextClips.PickRandom();
                }
                while (lastClip != null && contextClips.Count > 1 && (!allowRepeats && lastClip.Clip == clip.Clip));
                lastPlayedClips[layer][context] = clip;
                return clip;
            }
            return null; // No replacements available for the context.
        }

        /// <summary>
        /// Attempts to locate the <see cref="ReplacementClip"/> wrapping the provided <see cref="AudioClip"/>.
        /// Generally used to trace a Play(), Pause(), or Stop() on an <see cref="AudioClip"/> back to its
        /// <see cref="ReplacementClip"/>.
        /// </summary>
        /// <param name="clipName">The name of the clip for which to find the associated <see cref="ReplacementClip"/>.</param>
        /// <returns>The located <see cref="ReplacementClip"/> or null if not found.</returns>
        public ReplacementClip<MusicContext>? TryGetClip(string clipName) =>
            clipsSet.TryGetValue(clipName, out ReplacementClip<MusicContext> value) ? value : null;
    }
}

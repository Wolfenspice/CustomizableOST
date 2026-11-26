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

using UnityEngine;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Tracks attributes of a replacement clip.
    /// </summary>
    internal class ReplacementClip {
        /// <summary>
        /// The root mod directory.
        /// </summary>
        public readonly string ConfigRoot;

        /// <summary>
        /// The original full path of the loaded clip.
        /// </summary>
        public readonly string FullPath;

        /// <summary>
        /// The path of the file resolved to its mod source directory
        /// (i.e. resolved to <see cref="ConfigRoot"/>).
        /// </summary>
        public readonly string ResolvedPath;

        /// <summary>
        /// Tracks if loading the clip was attempted. Prevents attempting to
        /// reload the clip if it is not valid.
        /// </summary>
        private bool loadAttempted = false;

        /// <summary>
        /// The associated clip, loaded the first time it is requested.
        /// </summary>
        private AudioClip? clip = null;

        /// <summary>
        /// The loaded <see cref="AudioClip"/>.
        /// </summary>
        public AudioClip? Clip {
            get {
                if (clip == null && !loadAttempted) {
                    loadAttempted = true;
                    clip = ClipLoader.LoadClip(FullPath, ResolvedPath);
                }
                return clip;
            }
        }

        /// <summary>
        /// The <see cref="MusicContext"/> associated with the clip.
        /// </summary>
        public readonly MusicContext Context;

        /// <summary>
        /// Time interval within which a track for a particular context will be
        /// repeated instead of selecting a new track.
        /// </summary>
        public readonly double RepeatInterval = 0.0;

        /// <summary>
        /// The game time in seconds at which the clip was last played.
        /// </summary>
        public double LastPlayedTime { get; set; } = 0.0;

        /// <summary>
        /// The game time in seconds at which the clip was last paused.
        /// </summary>
        public double LastPausedTime { get; set; } = 0.0;

        /// <summary>
        /// The game time in seconds at which the clip was last stopped.
        /// </summary>
        public double LastStoppedTime { get; set; } = 0.0;

        /// <summary>
        /// Constructs a <see cref="ReplacementClip"/>.
        /// </summary>
        /// <param name="configRoot">The directory of .../Casualties Unknown/BepInEx/config/CustomizableOST.</param>
        /// <param name="fullPath">The full file path of the loaded clip.</param>
        /// <param name="context">The <see cref="MusicContext"/> associated with the clip.</param>
        /// <param name="repeatInterval">
        /// Time interval within which a track for a particular context will be
        /// repeated instead of selecting a new track.
        /// </param>
        public ReplacementClip(string configRoot, string fullPath, MusicContext context, double repeatInterval) {
            ConfigRoot = configRoot;
            FullPath = fullPath;
            int index = FullPath.IndexOf(ConfigRoot);
            ResolvedPath = (index == 0) ? FullPath.Remove(0, ConfigRoot.Length + 1) : FullPath;
            Context = context;
            RepeatInterval = repeatInterval;
            LastPlayedTime = 0.0f;
            LastPausedTime = 0.0f;
            LastStoppedTime = 0.0f;
        }
    }
}

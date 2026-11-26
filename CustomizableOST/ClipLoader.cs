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
using UnityEngine.Networking;

namespace Wolfenspice.CustomizableOST {
    internal static class ClipLoader {

        /// <summary>
        /// Maintains a mapping of supported file extension to <see cref="AudioType"/>.
        /// </summary>
        private static readonly IReadOnlyDictionary<string, AudioType> SupportedTypes = new Dictionary<string, AudioType>{
            { ".ogg", AudioType.OGGVORBIS },
            { ".wav", AudioType.WAV },
            { ".aif", AudioType.AIFF },
            { ".aiff", AudioType.AIFF },
            { ".acc", AudioType.ACC },
            { ".mp3", AudioType.MPEG },
            { ".mpg", AudioType.MPEG },
            { ".mpeg", AudioType.MPEG },
        };

        public static IEnumerable<FileInfo> WhereSupported(this IEnumerable<FileInfo> files) =>
            files.Where(file => SupportedTypes.ContainsKey(file.Extension.ToLower()));

        /// <summary>
        /// Attempts to load the clip specified by the provided path.
        /// </summary>
        /// <param name="path">The full path of the clip to load.</param>
        /// <param name="path">The path of the clip to load relative to the config root.</param>
        /// <returns>The loaded AudioClip or null if the clip failed to load.</returns>
        public static AudioClip? LoadClip(string fullPath, string shortPath) {
            if (!SupportedTypes.TryGetValue(Path.GetExtension(fullPath).ToLower(), out AudioType type)) {
                Logger.LogWarning($"Clip '{fullPath}' is not a supported audio file type.");
                return null;
            }
            using UnityWebRequest uwr = UnityWebRequestMultimedia.GetAudioClip(fullPath, type);
            uwr.SendWebRequest();
            try {
                while (!uwr.isDone) ;

                if (uwr.result == UnityWebRequest.Result.Success) {
                    var clip = DownloadHandlerAudioClip.GetContent(uwr);
                    clip.name = shortPath;
                    return clip;
                }
                else Logger.LogWarning($"Failed to load clip from {fullPath}: {uwr.error}");
            }
            catch (Exception err) {
                Logger.LogError($"Failed to load clip from {fullPath}: {err.Message}, {err.StackTrace}");
            }
            return null;
        }
    }
}

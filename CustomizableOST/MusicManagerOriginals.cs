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

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Maintains the original sound clips to allow them to be restored.
    /// </summary>
    internal class MusicManagerOriginals {
        private readonly AudioClip dyingClip;
        private readonly AudioClip deadClip;
        private readonly List<AudioClip> drones;
        private readonly List<List<AudioClip>> biomeMusic;

        public MusicManagerOriginals(MusicManager musicManager) {
            dyingClip = musicManager.dyingClip;
            deadClip = musicManager.deadClip;
            drones = [.. musicManager.droneSources.Select(source => source.clip)];
            biomeMusic = [.. musicManager.biomeMusic.Select(list => list.songs.ToList())];
        }

        public void RestoreOriginals(MusicManager musicManager) {
            musicManager.dyingClip = dyingClip;
            musicManager.deadClip = deadClip;
            for (int drone = 0; drone < musicManager.droneSources.Count; drone++) {
                musicManager.droneSources[drone].clip = drones[drone];
            }
            for (int layer = 0; layer < musicManager.biomeMusic.Count(); layer++) {
                musicManager.biomeMusic[layer].songs = [.. biomeMusic[layer]];
            }
            Logger.LogInfo($"Restored original game tracks.");
        }
    }
}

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

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Enumeration representing the different layers, because for some reason the game just uses magic
    /// numbers for this. The enumeration names correspond to expected directory names for track
    /// replacements.
    /// </summary>
    internal enum Layer {
        /// <summary>
        /// The tutorial layer, which is treated specially via WorldGeneration.world.biomeOverride.
        /// </summary>
        Tutorial = -1,

        /// <summary>
        /// The Gravel Lands layer, which is the first layer.
        /// </summary>
        GravelLands = 0,

        /// <summary>
        /// The Deeper Gravel Lands layer, which is the second layer.
        /// </summary>
        DeeperGravelLands = 1,

        /// <summary>
        /// The Dried Desert layer, which is the third layer.
        /// </summary>
        DriedDesert = 2,

        /// <summary>
        /// The Wasteland layer, which is the fourth layer.
        /// </summary>
        Wasteland = 3,

        /// <summary>
        /// The Overgrown Depths layer, which is the fifth layer.
        /// </summary>
        OvergrownDepths = 4,

        /// <summary>
        /// The Frozen Chasm layer, which is the sixth layer.
        /// </summary>
        FrozenChasm = 5,

        /// <summary>
        /// The Fungal Pools layer, which is the seventh layer.
        /// </summary>
        FungalPools = 6,

        /// <summary>
        /// The Crystalline Hollow layer, which is the eighth layer.
        /// </summary>
        CrystallineHollow = 7,

        /// <summary>
        /// The Geothermal Vents layer, which is the ninth layer.
        /// </summary>
        GeothermalVents = 8,

        /// <summary>
        /// WHERE WE MUST REACH, which is the tenth layer.
        /// </summary>
        WhereWeMustReach = 9,

        /// <summary>
        /// The Crimson Ascent layer, which is the eleventh layer.
        /// Note that the environment music for this layer is treated specially.
        /// </summary>
        CrimsonAscent = 10,

        /// <summary>
        /// The lab escape sequence.
        /// Note that the environment music for this layer is treated specially.
        /// </summary>
        LabEscape = 11,
    }
}

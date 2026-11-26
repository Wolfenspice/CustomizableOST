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
    /// Keeps track of how much game time has elapsed for duration calculations.
    /// </summary>
    internal static class TimeKeeper {
        /// <summary>
        /// The current game time measured in seconds.
        /// </summary>
        public static double Current { get; private set; }

        /// <summary>
        /// Increments the current game time by the provided delta value in seconds.
        /// </summary>
        /// <param name="deltaTime">The delta value to increment.</param>
        public static void AddDelta(double deltaTime) {
            // Detect and reset overflow.
            if (double.IsInfinity(Current) || double.IsNaN(Current)) {
                Current = 0.0f;
            }
            Current += deltaTime;
        }
    }
}

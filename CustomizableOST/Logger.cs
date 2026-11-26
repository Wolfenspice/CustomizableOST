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

using BepInEx.Logging;

namespace Wolfenspice.CustomizableOST {
    internal static class Logger {
        private static ManualLogSource? instance;
        public static void Initialize(ManualLogSource logger) {
            instance = logger;
        }
        public static void LogDebug(string message) {
            instance?.LogDebug(message);
        }
        public static void LogInfo(string message) {
            instance?.LogInfo(message);
        }
        public static void LogWarning(string message) {
            instance?.LogWarning(message);
        }
        public static void LogError(string message) {
            instance?.LogError(message);
        }
    }
}

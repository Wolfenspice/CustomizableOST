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

using BepInEx;
using HarmonyLib;
using System;
using System.IO;

namespace Wolfenspice.CustomizableOST {
    /// <summary>
    /// Defines the main plugin for the mod.
    /// </summary>
    [BepInPlugin(ModGUID, ModName, ModVersion)]
    public class Plugin : BaseUnityPlugin {
        public const string ModGUID = "com.Wolfenspice.CustomizableOST";
        public const string ModName = "CustomizableOST";
        public const string ModVersion = "1.0.0";

        private readonly Harmony _harmony = new(ModGUID);
        public static Plugin? Instance { get; private set; } = null;

        /// <summary>
        /// Makes a template mod folder with all possible replacement directories.
        /// </summary>
        private static void MakeTemplateModDirectories(DirectoryInfo configRoot) {
            string templateDirectory = Path.Combine(configRoot.FullName, "Template_Custom_Soundtrack_Mod");
            string layerOverrides = Path.Combine(templateDirectory, "LayerOverrides");
            foreach (MusicContext context in Enum.GetValues(typeof(MusicContext))) {
                Directory.CreateDirectory(Path.Combine(templateDirectory, context.ToString()));
                foreach (Layer layer in Enum.GetValues(typeof(Layer))) {
                    Directory.CreateDirectory(Path.Combine(layerOverrides, layer.ToString(), context.ToString()));
                }
            }
            Directory.CreateDirectory(Path.Combine(templateDirectory, "MainMenu"));
        }

        /// <summary>
        /// Invoked when the plugin is initialized.
        /// </summary>
        public void Awake() {
            CustomizableOST.Logger.Initialize(base.Logger);
            Instance = this;
            CustomizableOST.Logger.LogInfo($"{ModName} is discovering OST replacements.");
            var bepinexRoot = new DirectoryInfo(Path.GetDirectoryName(Info.Location)).Parent.Parent;
            if (bepinexRoot.Name.ToLower() != "bepinex") {
                CustomizableOST.Logger.LogError(
                    $"Unexpected BepInEx root directory: {bepinexRoot.FullName}. CustomizableOST must be " +
                    "installed as 'Casualties Unknown/BepInEx/plugins/CustomizableOST/CustomizableOST.dll'."
                );
            }
            else {
                try {
                    var configRoot = new DirectoryInfo(Path.Combine(bepinexRoot.FullName, "config", ModName));
                    Directory.CreateDirectory(configRoot.FullName); // Ensure the config directory exists.
                    MakeTemplateModDirectories(configRoot);
                    ReplacementManager.Initialize(configRoot);
                    _harmony.PatchAll();
                    CustomizableOST.Logger.LogInfo($"Plugin '{ModName}' is loaded!");
                }
                catch (System.Exception ex) {
                    CustomizableOST.Logger.LogError($"Failed to initialize {ModName}: {ex.Message}\n{ex.StackTrace}");
                }
            }
        }
    }
}

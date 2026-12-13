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
    /// Enumeration representing the different music contexts. Enumerations
    /// are valued by the magic numbers in the droneSources array that control which
    /// tracks are played in which context. The enumeration names correspond to
    /// expected directory names for track replacements.
    /// </summary>
    internal enum MusicContext {
        /// <summary>
        /// Played when pain is high.
        /// </summary>
        Pain = 0, //"PainDrone" clip.

        /// <summary>
        /// Played while the player is in critical condition.
        /// </summary>
        CriticalCondition = 1, //"isthistheend" clip.

        /// <summary>
        /// Played when stamina is drained.
        /// </summary>
        OutOfBreath = 2, //"exhausted" clip.

        /// <summary>
        /// Played when energy is critically low.
        /// </summary>
        Exhausted = 3, //"tired" clip.

        /// <summary>
        /// Played while being irradiated.
        /// </summary>
        Radiation = 4, //"Biohazard" clip.

        /// <summary>
        /// Played when entering combat with a crawler.
        /// </summary>
        CrawlerCombat = 5, //"SpidersInTheDark" clip.

        /// <summary>
        /// Played when mood is critically low.
        /// </summary>
        Despair = 6, //"despair" clip.

        /// <summary>
        /// Played for a generic hostile encounter in different scenarios.
        /// </summary>
        HostileEncounter = 7, //"HostileEncounter" clip.

        /// <summary>
        /// Played while submersed and blood oxygen begins to drop.
        /// </summary>
        Drowning = 8, //"drowning" clip.

        /// <summary>
        /// Played when entering combat with ticks.
        /// </summary>
        TickCombat = 9, //"TheresHundreds" clip.

        /// <summary>
        /// Played during the first phase of the thornback fight.
        /// </summary>
        ThornbackPhaseOne = 10, //"RUN_FOR_YOUR_LIFE" clip.

        /// <summary>
        /// Played when entering combat with a snow strider.
        /// </summary>
        SnowCombat = 11, //"CombatInTheCold" clip.

        /// <summary>
        /// Played when a survivor becomes hostile.
        /// </summary>
        HostileSurvivor = 12, //"amurderofyourown" clip.

        /// <summary>
        /// Played while an earthquake is ongoing.
        /// </summary>
        Earthquake = 13, //"CaveIn" clip.

        /// <summary>
        /// Played when the Rad Line is close.
        /// </summary>
        RadLine = 14, //"radlinepulse" clip.

        /// <summary>
        /// Played during the second phase of the thornback fight.
        /// </summary>
        ThornbackPhaseTwo = 15, //"CHASE_IT_DOWN" clip.

        /// <summary>
        /// Played while the trader menu is open.
        /// </summary>
        TraderMenu = 16, //"FamiliarFace" clip.

        /// <summary>
        /// Played when entering combat in any of the tutorial levels.
        /// </summary>
        TutorialCombat = 17, //"ThreatSimulacrum" clip.

        /// <summary>
        /// Played when entering combat in the eighth layer.
        /// </summary>
        ParanormalCombat = 18, //"paranormalthreat" clip.

        /// <summary>
        /// Played when entering combat with a laser drone.
        /// </summary>
        LaserDroneCombat = 19, //"ScorchedSteel" clip.

        /// <summary>
        /// Played while exploring a layer.
        /// </summary>
        Environment = -1, // No entry in the droneSources array. Managed by the biomeSources member on the MusicManager.

        /// <summary>
        /// Played when near death.
        /// </summary>
        Dying = -3, // No entry in the droneSources array. Separate clip member on the MusicManager.

        /// <summary>
        /// Played after dying.
        /// </summary>
        Dead = -4, // No entry in the droneSources array. Separate clip member on the MusicManager.

        /// <summary>
        /// Played when defeating the elder thornback.
        /// </summary>
        ThornbackDefeat = -5, // No entry in the droneSources array. Played directly by asset name. "thornbackDefeat" clip.

        /// <summary>
        /// Played when leveling up.
        /// </summary>
        LevelUp = -6, // No entry in the droneSources array. Played directly by asset name. "levelup" clip.

        /// <summary>
        /// Played when last stand activates.
        /// </summary>
        LastStand = -7,
    }

    /// <summary>
    /// Enumeration representing the different possible tracks for the Crimson Ascent, which is
    /// treated differently in the base game. Enumerations are valued by the index in the "songs"
    /// array for <see cref="MusicManager.biomeSources"/>[10].
    /// </summary>
    internal enum AscentContext {
        /// <summary>
        /// Played while climbing the crimson ascent layer. Fades into <see cref="Ascent2"/>
        /// as the player ascends.
        /// </summary>
        Ascent1 = 0, // Managed by biomeSources[10] on the MusicManager. "Ascent1" clip.

        /// <summary>
        /// Played while climbing the crimson ascent layer. Fades from <see cref="Ascent1"/> and
        /// fades into <see cref="Ascent3"/> as the player ascends.
        /// </summary>
        Ascent2, // Managed by biomeSources[10] on the MusicManager. "Ascent2" clip.

        /// <summary>
        /// Played while climbing the crimson ascent layer. Fades from <see cref="Ascent2"/> and
        /// fades into <see cref="Ascent4"/> as the player ascends.
        /// as the player ascends.
        /// </summary>
        Ascent3, // Managed by biomeSources[10] on the MusicManager. "Ascent3" clip.

        /// <summary>
        /// Played while climbing the crimson ascent layer. Fades from <see cref="Ascent3"/>
        /// as the player ascends.
        /// </summary>
        Ascent4, // Managed by biomeSources[10] on the MusicManager. "Ascent4" clip.
    }

    /// <summary>
    /// Enumeration representing the different possible tracks for the Escape sequence, which is
    /// treated differently in the base game. Enumerations are valued by the index in the "songs"
    /// array for <see cref="MusicManager.biomeSources"/>[11].
    /// </summary>
    internal enum EscapeContext {
        /// <summary>
        /// Played during the escape sequence. Fades into the <see cref="EscapeCombat"/> track
        /// if entering combat.
        /// </summary>
        Escape = 1, // Managed by biomeSources[11] on the MusicManager. "escapenew1" clip.

        /// <summary>
        /// Played during the escape sequence. Fades from the <see cref="Escape"/> track when
        /// entering combat.
        /// </summary>
        EscapeCombat = 2, // Managed by biomeSources[11] on the MusicManager. "escapenew2" clip.
    }
}

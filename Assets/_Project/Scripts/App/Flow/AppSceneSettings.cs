using BMX.Gameplay.Race;
using UnityEngine;

namespace BMX.App.Flow
{
    /// <summary>Scene names (as in the Build Profile scene list), the level catalog and the level raced before the player picks one.</summary>
    [CreateAssetMenu(menuName = "BMX/App/App Scene Settings", fileName = "AppSceneSettings")]
    public sealed class AppSceneSettings : ScriptableObject
    {
        [SerializeField, Tooltip("Menu scene name. Not in the Build Profile = Boot goes straight to the race.")]
        private string _menuScene = "Menu";
        [SerializeField, Tooltip("The race scene (systems only, D18).")]
        private string _raceScene = "Race";
        [SerializeField, Tooltip("Menu level list and \"Next\" order.")]
        private LevelCatalog _levels;
        [SerializeField, Tooltip("GameRoot.SelectedLevel at launch. Empty = first level in the catalog.")]
        private LevelDefinition _defaultLevel;

        public string MenuScene => _menuScene;
        public string RaceScene => _raceScene;
        public LevelCatalog Levels => _levels;
        public LevelDefinition DefaultLevel => _defaultLevel;
    }
}

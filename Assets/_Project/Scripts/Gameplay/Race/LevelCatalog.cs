using System.Collections.Generic;
using UnityEngine;

namespace BMX.Gameplay.Race
{
    /// <summary>All playable levels in unlock order (menu list, "Next" on Results). The first is always unlocked.</summary>
    [CreateAssetMenu(menuName = "BMX/Race/Level Catalog", fileName = "LevelCatalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField, Tooltip("Unlock order: the first is always unlocked; finishing a level unlocks the next.")]
        private LevelDefinition[] _levels = new LevelDefinition[0];

        public IReadOnlyList<LevelDefinition> Levels => _levels;
        public int Count => _levels.Length;

        public int IndexOf(LevelDefinition level)
        {
            if (level == null) return -1;

            for (int i = 0; i < _levels.Length; i++)
                if (_levels[i] == level) return i;
            return -1;
        }

        /// <summary>Null when <paramref name="level"/> is the last one or not in the catalog.</summary>
        public LevelDefinition NextAfter(LevelDefinition level)
        {
            int index = IndexOf(level);
            return index >= 0 && index + 1 < _levels.Length ? _levels[index + 1] : null;
        }
    }
}

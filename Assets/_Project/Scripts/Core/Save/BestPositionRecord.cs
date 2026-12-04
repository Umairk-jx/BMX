using System;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary>Best finishing position (1 = first) on one level.</summary>
    [Serializable]
    public struct BestPositionRecord
    {
        [SerializeField] private string _levelId;
        [SerializeField] private int _position;

        public BestPositionRecord(string levelId, int position)
        {
            _levelId = levelId;
            _position = position;
        }

        public string LevelId => _levelId;
        public int Position => _position;
    }
}

using System;
using UnityEngine;

namespace BMX.Core.Save
{
    /// <summary>Reads only the version of a save; a missing field reads as 0 (saves written before versioning).</summary>
    [Serializable]
    internal struct SaveVersionHeader
    {
        [SerializeField] private int _version;

        public int Version => _version;
    }
}

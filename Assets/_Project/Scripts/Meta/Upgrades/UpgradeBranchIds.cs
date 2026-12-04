using System;

namespace BMX.Meta.Upgrades
{
    /// <summary>D26: save ids per branch (SaveData upgrade records). Never rename an id: saved levels would be lost.</summary>
    public static class UpgradeBranchIds
    {
        public const int Count = 3;

        public const string Tires = "tires";
        public const string Body = "body";
        public const string Nitro = "nitro";

        public static string ToId(this UpgradeBranch branch)
        {
            switch (branch)
            {
                case UpgradeBranch.Tires: return Tires;
                case UpgradeBranch.Body: return Body;
                case UpgradeBranch.Nitro: return Nitro;
                default: throw new ArgumentOutOfRangeException(nameof(branch), branch, "Unknown upgrade branch.");
            }
        }
    }
}

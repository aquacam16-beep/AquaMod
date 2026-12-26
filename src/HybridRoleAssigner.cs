using System;
using System.Collections.Generic;
using System.Linq;

namespace AquaMod
{
    public enum HybridMode
    {
        ExclusiveHostOnly,
        Shared
    }

    public class PlayerInfo
    {
        public int PlayerId { get; set; }
        public bool IsHost { get; set; }
        public bool IsImpostor { get; set; }
    }

    public static class HybridRoleAssigner
    {
        public static List<int> Assign(
            List<PlayerInfo> players,
            HybridMode mode)
        {
            if (players == null)
                throw new ArgumentNullException(nameof(players));

            if (mode == HybridMode.ExclusiveHostOnly)
            {
                return players
                    .Where(p => p.IsHost && p.IsImpostor)
                    .Select(p => p.PlayerId)
                    .ToList();
            }

            return players
                .Where(p => p.IsImpostor)
                .Select(p => p.PlayerId)
                .ToList();
        }
    }
}

using System;
using System.Collections.Generic;

namespace vMenuClient
{
    public static class HiddenPlayers
    {
        private static readonly HashSet<int> serverIds = new();
        private static readonly HashSet<int> eventServerIds = new();

        public static event Action OnUpdated;

        public static bool IsHidden(int serverId)
        {
            return serverIds.Contains(serverId) || eventServerIds.Contains(serverId);
        }

        // Keep per-viewer event visibility separate from the server's permanent
        // hidden-player list: either source can refresh without revealing it.
        public static void SetEventServerIds(IEnumerable<int> hiddenServerIds)
        {
            var next = new HashSet<int>();
            foreach (var id in hiddenServerIds ?? Array.Empty<int>())
            {
                if (id > 0) next.Add(id);
            }
            if (eventServerIds.SetEquals(next)) return;
            eventServerIds.Clear();
            eventServerIds.UnionWith(next);
            OnUpdated?.Invoke();
        }

        public static void SetServerIds(IEnumerable<int> hiddenServerIds)
        {
            var nextServerIds = new HashSet<int>();

            foreach (var serverId in hiddenServerIds ?? Array.Empty<int>())
            {
                if (serverId > 0)
                {
                    nextServerIds.Add(serverId);
                }
            }

            if (serverIds.SetEquals(nextServerIds))
            {
                return;
            }

            serverIds.Clear();
            foreach (var serverId in nextServerIds)
            {
                serverIds.Add(serverId);
            }

            OnUpdated?.Invoke();
        }
    }

}

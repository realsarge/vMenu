using System;
using vMenuClient;

var updates = 0;
HiddenPlayers.OnUpdated += () => updates++;
void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
HiddenPlayers.SetServerIds(new[] { 11 });
HiddenPlayers.SetEventServerIds(new[] { 22, -1, 0, 22 });
Check(HiddenPlayers.IsHidden(11) && HiddenPlayers.IsHidden(22), "Both sources must hide players");
Check(!HiddenPlayers.IsHidden(0) && !HiddenPlayers.IsHidden(-1), "Invalid IDs must be ignored");
Check(updates == 2, "Each changed source must invalidate tags/lists");
HiddenPlayers.SetEventServerIds(new[] { 22 });
Check(updates == 2, "Repeated snapshots must not recreate tags");
HiddenPlayers.SetServerIds(new[] { 33 });
Check(HiddenPlayers.IsHidden(22) && HiddenPlayers.IsHidden(33) && !HiddenPlayers.IsHidden(11), "Permanent refresh must retain event visibility");
HiddenPlayers.SetEventServerIds(null);
Check(!HiddenPlayers.IsHidden(22) && HiddenPlayers.IsHidden(33), "Event stop must retain permanent hidden list");
HiddenPlayers.SetEventServerIds(new[] { 33 });
HiddenPlayers.SetServerIds(null);
Check(HiddenPlayers.IsHidden(33), "Event visibility must survive permanent list clearing");
HiddenPlayers.SetEventServerIds(Array.Empty<int>());
Check(!HiddenPlayers.IsHidden(33), "Both sources cleared must restore visibility");
Console.WriteLine("8 visibility registry checks passed.");

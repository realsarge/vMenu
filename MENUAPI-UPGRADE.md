# MenuAPI control compatibility — 4 November 2026

The FiveM Legacy dependency is pinned to MenuAPI.FiveM 3.2.4. This version
rejects control values outside 0–402 before querying control natives. GTA
executable 3788 and newer clamp invalid controls to 0 (V), so the old use of
`MenuController.MenuToggleKey = (Control)(-1)` otherwise opens vMenu on V as
well as its configured F1 key.

Upstream fix: https://github.com/TomGrobbe/vMenu/pull/584

Build with `dotnet build vMenu/vMenuClient.csproj -c Release`. The game
repository ships the official 3.2.4 NuGet `lib/net452/MenuAPI.dll` in vMenu,
BigDaddy-TrafficControl and BigDaddy-VehicleDamage. All three previously
contained the same official 3.2.2 DLL. Their existing client member references
were checked against the replacement; no client assembly replacement is
required for this dependency update. Keep the game resources' existing
custom assemblies and configuration.

Replacement DLL SHA-256:
`4cd05edce391a20edc3c52befaa4c78ea3ffe25e0a09fe938920ee7d7c2da5a5`.

Do not substitute MenuAPI 4.x for this control fix: it has a separate UI
migration. Reconnect to the updated Dev resource and check that F1 opens
vMenu while V only changes the camera, with no TrafficControl popup.
Production vMenu hot reloads are disruptive on populated Code6 servers;
activate during an authorized maintenance or low-population window.

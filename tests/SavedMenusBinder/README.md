# Saved menu Mono binder regression

Build the client, then run:

    dotnet run --project tests/SavedMenusBinder -c Release -- build/vMenu/vMenuClient.net.dll

The harness decodes IL from the actual compiled client without loading CitizenFX.
It rejects Microsoft.CSharp.RuntimeBinder calls in MpPedCustomization,
SavedVehicles, PlayerAppearance and all their generated handlers/state machines.
The previous shipped DLL has 68 such calls, including the reported category
conversion at MpPedCustomization.cs:3176; the fixed assembly has zero.
ItemData is declared dynamic by MenuAPI: cast through object before a concrete
cast, or use a typed pattern. A direct concrete cast can still invoke the binder.

This checks the compiler boundary only. On Dev, load existing MP character
categories and characters, saved peds, vehicles by category and class; exercise
category assignment, icons and clothing collections. Confirm there are no binder
exceptions in F8. Do not delete client KVP saves or change their storage format.

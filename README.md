# Ursula Fire Form for AI LIMIT

Early single-player prototype for the Steam version of **AI LIMIT**. It uses the game's own Ursula fire VFX at runtime; no game assets are included.

## Prototype controls

- **5**: select Ursula Fire Form. The current special-skill icon temporarily uses Shield (`1002`) as a placeholder.
- **Hold Ctrl**: hide Arrisa in the fire form while retaining normal movement.
- **Release Ctrl**: leave the form.
- **1–4**: return to the corresponding native special skill.

Sync Rate consumption, balance, damage and permanent invincibility are intentionally outside the first prototype.

The same project also targets unlimited Envenomed Needle and Phosphorous Dart: no stock consumption, no quantity HUD and no zero-stock use restriction. Their normal animations and combat rules remain unchanged.

## Status

Work in progress. Do not treat source builds as a tested release until the in-game checklist in `MODLOG.md` is complete.

## Build requirements

- AI LIMIT installed through Steam.
- MelonLoader **0.7.3** with generated IL2CPP interop assemblies for the installed game.
- .NET 6 SDK.

```powershell
.\build.ps1
```

If the game is installed elsewhere:

```powershell
.\build.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\AI Limit'
```

The DLL is written to `artifacts/UrsulaForm.dll`. Manual installation means copying that DLL to the game's `Mods` folder. Remove it to disable the mod.

## Safety and content

Single-player use only. The mod does not include, extract or redistribute game files, animations, textures or decompiled source. Unity and MelonLoader belong to their respective authors. Built with AI assistance.

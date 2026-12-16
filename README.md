# Trudograd.NuclearEdition (fork)

Modification for the game Atom RPG Trudograd.

This fork is based on the upstream `master` branch (`935fa31`) and includes the
fixes from [PR #2](https://github.com/Albeoris/Trudograd.NuclearEdition/pull/2).
Original modification by [Albeoris](https://github.com/Albeoris/Trudograd.NuclearEdition).

## Installation

- Unpack [BepInEx_x64_5.4.18.0.zip](https://github.com/juliansy/Trudograd.NuclearEdition/releases/download/v2026.12.16/BepInEx_x64_5.4.18.0.zip) into the game folder.
- Unpack [AtomRPG_Trudograd_Mod_NuclearEdition_v2026.12.16.zip](https://github.com/juliansy/Trudograd.NuclearEdition/releases/download/v2026.12.16/AtomRPG_Trudograd_Mod_NuclearEdition_v2026.12.16.zip) into the game folder.

If you are already using BepInEx to load other mods, use the most recent version of the loader.

## Deinstallation

- To remove the mod, delete `$GameFolder$\BepInEx\plugins\Trudograd.NuclearEdition.dll`.
- To remove the mod launcher, delete `$GameFolder$\winhttp.dll`.

## Configuration

- The configuration file is `BepInEx/config/Trudograd.NuclearEdition.cfg`.
- The old path `BepInEx/plugins/Config.txt` is deprecated. If the new file does not exist, the old file is read once and migrated automatically. Stop editing the old file after migration.
- Configuration changes are reloaded live without restarting the game.

## Feature status

| Feature | Status | Current behavior |
| --- | --- | --- |
| Better Bombagan controls | Working | `Bombagan.ClickOnceToPlayCard` (single click plays a card; dragging is disabled), `Bombagan.RightClickToDiscardCard` (right-click discards a card instead of showing its description), `Bombagan.PlayerRoundEndAuto` and `Bombagan.OpponentRoundEndAuto` (rounds end automatically when no cards are available). All four options default to `false`. |
| Better Dialogs | Deprecated / not working on the current game build | The upstream chance-display option is kept only for compatibility with old configuration files. Dialog text handling changed in the game, so chance display is not verified and is treated as unsupported in this fork. Leave `Dialog.DisplayChanceSuccess = 0` (default). |
| Better Highlight (locked containers and doors) | Working | Locked containers and doors use a violet outline with the native breathing effect in both normal highlight mode and scanner mode. Empty containers/characters keep their vanilla gray highlight; other loot color behavior is unchanged. |
| Better Scanner | Working | Scanner mode highlights locked containers/doors and non-container highlightable objects (signs, statues, etc.); empty unlocked containers and characters stay excluded. `Scanner.DoNotHighlightEmptyContainers` (default `true`) filters empty containers, and `Scanner.DoNotHighlightItems` filters standalone items by localized name (semicolon-separated). While the normal highlight mode is active, the scanner wave and loop beep are stopped and resume when returning to scanner mode. |
| Scanner audio and wave options | Working | `Scanner.MuteSound` mutes the scanner's looping beep (default `false`, vanilla sound). `Scanner.WaveBrightness` scales the green scanner wave: `0` hides the wave ring without disabling scanning, `10` is vanilla brightness (default), and values above `10` brighten it. |
| Better Camera | Working | Camera follow works while the follow key is held (vanilla behavior). Set `Camera.ToggleFollow = true` to switch it to press-to-toggle; the state resets on scene changes. |
| Auto-lockpick | Working | While highlight is active near a locked door or container (including scanner highlight mode), the mod uses a key from any party member if available, otherwise the party member with the highest Lockpick skill picks the lock. |

## Fork changes

- Fixed locked container/door highlighting for the current game version (dedicated locked selection type and color).
- Fixed highlight filtering so locked doors/containers enter the highlight list in normal and scanner modes.
- Added scanner highlighting for non-container highlightable objects and kept auto-lockpick working in scanner mode.
- Stopped the scanner wave and beep while normal highlight mode is active.
- Added `Scanner.MuteSound`, `Scanner.WaveBrightness` and `Camera.ToggleFollow` options.
- Moved the configuration to the standard BepInEx config directory with live reload and legacy `Config.txt` migration.
- Kept new option defaults vanilla-compatible; upstream Bombagan and Dialog code paths were not otherwise changed.

## Credits and license

Original modification by Albeoris. This fork keeps the upstream MIT license.

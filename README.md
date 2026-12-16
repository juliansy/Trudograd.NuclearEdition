# Trudograd.NuclearEdition (community fork, bilingual)

**English** | [简体中文](README.zh-CN.md)

Modification for the game Atom RPG Trudograd.

This fork is based on the upstream `master` branch (`935fa31`) and includes the
fixes from [PR #2](https://github.com/Albeoris/Trudograd.NuclearEdition/pull/2),
plus dialog chance fixes for Asian languages, primary stat checks and encounter
probability checks.
Original modification by [Albeoris](https://github.com/Albeoris/Trudograd.NuclearEdition).

## Installation

- Unpack [BepInEx_x64_5.4.18.0.zip](https://github.com/juliansy/Trudograd.NuclearEdition/releases/download/v2026.12.16/BepInEx_x64_5.4.18.0.zip) into the game folder.
- Unpack [AtomRPG_Trudograd_Mod_NuclearEdition_v2026.12.17.zip](https://github.com/juliansy/Trudograd.NuclearEdition/releases/download/v2026.12.17/AtomRPG_Trudograd_Mod_NuclearEdition_v2026.12.17.zip) into the game folder.

If you are already using BepInEx to load other mods, use the most recent version of the loader.

## Deinstallation

- To remove the mod, delete `$GameFolder$\BepInEx\plugins\Trudograd.NuclearEdition.dll`.
- To remove the mod launcher, delete `$GameFolder$\winhttp.dll`.

## Configuration

- The configuration file is `BepInEx/config/Trudograd.NuclearEdition.cfg`.
- The old path `BepInEx/plugins/Config.txt` is deprecated. If the new file does not exist, the old file is read once and migrated automatically. Stop editing the old file after migration.
- Configuration changes are reloaded live without restarting the game.
- New options keep vanilla-compatible defaults. Better Dialogs is off by default (`Dialog.DisplayChanceSuccess = 0`); enable it with `1` (color segments), `2` (gradient), `3` (percentage) or `4` (exact value).

## Feature status

| Feature | Status | Current behavior |
| --- | --- | --- |
| Better Bombagan controls | Working | `Bombagan.ClickOnceToPlayCard` (single click plays a card; dragging is disabled), `Bombagan.RightClickToDiscardCard` (right-click discards a card instead of showing its description), `Bombagan.PlayerRoundEndAuto` and `Bombagan.OpponentRoundEndAuto` (rounds end automatically when no cards are available). All four options default to `false`. |
| Better Dialogs | Working | Colors dialog skill/stat checks. Supports `HasSkillNode` fixed skill checks, `HasStatNode` primary stat checks, condition wrapper nodes (for example `NotebookHasNoteNode`), and encounter probability checks via `DiceByValueNode` / `EncounterInitChanceNode`. Fixes `<b>` markup for Asian languages (zh/cht/jp/ko). Main stat checks use `Dialog.DisplayChanceStatInaccuracy` (default `1`); probability checks use thresholds `Dialog.ProbabilityLowThreshold` (default `50`) and `Dialog.ProbabilityHighThreshold` (default `80`). `EncounterDiceNode` and Math/Random expression chains are not covered yet. Default `Dialog.DisplayChanceSuccess = 0` (off). |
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
- Fixed Better Dialogs markup for Asian languages and extended it with primary stat checks, wrapped condition nodes, and encounter probability checks (`DiceByValueNode` / `EncounterInitChanceNode`).
- Added `Dialog.DisplayChanceStatInaccuracy`, `Dialog.ProbabilityLowThreshold` and `Dialog.ProbabilityHighThreshold`.
- Kept new option defaults vanilla-compatible.

## Credits and license

Original modification by Albeoris. This fork keeps the upstream MIT license.
See [LICENSE](LICENSE) for the full license text.

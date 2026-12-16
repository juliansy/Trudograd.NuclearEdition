# Trudograd.NuclearEdition（社区 fork，中英双语）

[English](README.md) | **简体中文**

《ATOM RPG Trudograd》游戏修改。

本分支基于上游 `master` 分支（`935fa31`），包含 [PR #2](https://github.com/Albeoris/Trudograd.NuclearEdition/pull/2) 的修复，以及对对话成功率的修复与扩展：支持亚洲语言标签、主属性检定和遭遇概率检定。
原版修改由 [Albeoris](https://github.com/Albeoris/Trudograd.NuclearEdition) 制作。

## 安装

- 将 [BepInEx_x64_5.4.18.0.zip](https://github.com/juliansy/Trudograd.NuclearEdition/releases/download/v2026.12.16/BepInEx_x64_5.4.18.0.zip) 解压到游戏根目录。
- 将 [AtomRPG_Trudograd_Mod_NuclearEdition_v2026.12.17.zip](https://github.com/juliansy/Trudograd.NuclearEdition/releases/download/v2026.12.17/AtomRPG_Trudograd_Mod_NuclearEdition_v2026.12.17.zip) 解压到游戏根目录。

如果你已经安装了 BepInEx 来加载其他 mod，请使用最新的 BepInEx 版本。

## 卸载

- 删除 `$GameFolder$\BepInEx\plugins\Trudograd.NuclearEdition.dll`。
- 删除 `$GameFolder$\winhttp.dll`。

## 配置

- 配置文件路径：`BepInEx/config/Trudograd.NuclearEdition.cfg`。
- 旧路径 `BepInEx/plugins/Config.txt` 已废弃。如果新配置文件不存在，会读取旧文件一次并自动迁移。迁移后不要再编辑旧文件。
- 修改配置文件后无需重启游戏，会自动热重载。
- 新增选项默认保持原版行为。对话成功率显示默认关闭（`Dialog.DisplayChanceSuccess = 0`）；可用 `1`（颜色分段）、`2`（颜色渐变）、`3`（百分比）或 `4`（精确数值）开启。

## 功能状态

| 功能 | 状态 | 当前行为 |
| --- | --- | --- |
| 更好的 Bombagan 控制 | 可用 | `Bombagan.ClickOnceToPlayCard`（单击出牌，不能拖拽）、`Bombagan.RightClickToDiscardCard`（右键弃牌，替代说明查看）、`Bombagan.PlayerRoundEndAuto` 和 `Bombagan.OpponentRoundEndAuto`（没有可用卡牌时自动结束回合）。四项默认均为 `false`。 |
| 更好的对话（Better Dialogs） | 可用 | 给对话中的技能/主属性检定染色。支持 `HasSkillNode` 固定技能检定、`HasStatNode` 主属性检定、条件包装节点（例如 `NotebookHasNoteNode`），以及遭遇概率检定 `DiceByValueNode` / `EncounterInitChanceNode`。修复亚洲语言（zh/cht/jp/ko）下的 `<b>` 粗体标签问题。主属性检定误差由 `Dialog.DisplayChanceStatInaccuracy` 控制（默认 `1`）；概率检定阈值由 `Dialog.ProbabilityLowThreshold`（默认 `50`）和 `Dialog.ProbabilityHighThreshold`（默认 `80`）控制。暂不支持 `EncounterDiceNode` 和 Math/Random 表达式链。默认 `Dialog.DisplayChanceSuccess = 0`（关闭）。 |
| 更好的高亮（上锁容器与门） | 可用 | 上锁的容器和门在普通高亮模式和扫描仪模式下都显示紫色轮廓，并保留原版呼吸效果。空容器/角色保持原版灰色高亮；其他物品颜色行为不变。 |
| 更好的扫描仪 | 可用 | 扫描仪模式会高亮上锁的容器/门和非容器的可高亮物体（门牌、雕塑等）；空且未上锁的容器和角色仍不显示。`Scanner.DoNotHighlightEmptyContainers`（默认 `true`）过滤空容器；`Scanner.DoNotHighlightItems` 按本地化物品名过滤散落物品（分号分隔）。普通高亮模式开启时会停止扫描仪光波和循环提示音，返回扫描仪模式后恢复。 |
| 扫描仪音效与光波选项 | 可用 | `Scanner.MuteSound` 静音扫描仪循环提示音（默认 `false`，保留原版声音）。`Scanner.WaveBrightness` 控制绿色光波亮度：`0` 隐藏光波圆环但扫描高亮仍工作，`10` 为原版亮度（默认），大于 `10` 时更亮。 |
| 更好的镜头 | 可用 | 默认按住键时镜头跟随角色（原版行为）。设置 `Camera.ToggleFollow = true` 后改为按键切换；场景切换时状态重置。 |
| 自动开锁 | 可用 | 高亮激活时（包括扫描仪高亮模式），靠近上锁的门/容器会优先使用队伍中任一成员的开锁工具；没有工具时由开锁技能最高的队员开锁。 |

## 本 fork 的改动

- 修复当前游戏版本下上锁容器/门的紫色高亮（新增专门的上锁选择类型和颜色）。
- 修复高亮过滤逻辑，让上锁的门/容器进入普通高亮和扫描仪高亮列表。
- 扫描仪模式补充高亮非容器可高亮物体，并让自动开锁在扫描仪模式下继续工作。
- 普通高亮模式开启时停止扫描仪光波和提示音。
- 新增 `Scanner.MuteSound`、`Scanner.WaveBrightness`、`Camera.ToggleFollow` 选项。
- 把配置迁移到 BepInEx 标准配置目录，支持热重载和旧 `Config.txt` 自动迁移。
- 修复亚洲语言下 Better Dialogs 的粗体标签，并扩展支持主属性检定、条件包装节点和遭遇概率检定（`DiceByValueNode` / `EncounterInitChanceNode`）。
- 新增 `Dialog.DisplayChanceStatInaccuracy`、`Dialog.ProbabilityLowThreshold`、`Dialog.ProbabilityHighThreshold`。
- 新增选项默认保持与原版兼容。

## 致谢与许可

原版修改由 Albeoris 制作。本 fork 沿用上游 MIT 许可证。
完整许可证见 [LICENSE](LICENSE)。

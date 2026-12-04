# 项目说明

## 术语约定

- “上游”默认指 fork 的源仓库 `Critical-Impact/InventoryTools`，即本仓库已配置的 `upstream` remote。
- 当我要求“拉取上游更新”“同步上游”“处理合并冲突”时，默认指从 `upstream` remote 拉取并合并到当前仓库的 `main` 分支。
- “原仓库”“源仓库”同样指 `upstream`；`origin` 指本仓库自身 `ahjsrhj/InventoryToolsCN`，除非另有说明。

本项目是开源项目的中文分支。后续同步上游内容时，请特别留意翻译相关问题：

- 新增的用户可见内容需要翻译成中文。
- 合并冲突时，先判断冲突内容是否涉及翻译；若涉及，应保留中文译文，而不是直接用上游英文覆盖。
- 合并或同步翻译时，检查现有中文文案是否仍准确、自然，确认是否需要更新。

## 子模块约定

- `CriticalCommonLib` 子模块指向本仓库自己的 fork `ahjsrhj/CriticalCommonLib`，国服修复在 `zh-cn-translation` 分支上维护。
- 同步上游变更时，必须保留国服雇员库存读取的修复（提交 `45fa3c5e3db3522b8810bc3310634f0ee7d07bc0`，以及其后续国服修复），不得直接用上游子模块指针覆盖。若上游同步提交包含新的子模块版本，应先确认这些修复是否已被完整合并；未确认前不得更新该子模块指针。
- 向上游同步 `CriticalCommonLib` 的更新时，应先在 fork 的 `zh-cn-translation` 分支上合并上游 `main` 并解决冲突，再更新本仓库的子模块指针。

## 版本号规则

- 本仓库版本使用四段式版本号 `主版本.次版本.修订版本.CN修补版本`。
- 前三位必须跟随上游项目版本，禁止仅为本仓库自身的修改而变更。
- 第四位是 CN 分支修补版本，只允许由本仓库递增。
- 前三位只有在同步上游变更时才允许调整；普通翻译、配置或代码修改不得单独修改前三位。
- 第四位可在 CN 分支发布修补时递增，包括普通翻译、配置或代码修复，但不得修改前三位。
- 发布标签、程序集版本和 `DalamudPlugins/pluginmaster.json` 中的版本必须使用同一个四段式版本号。

## 发布流程

当我要求“发布新版本”“发布”“走发布流程”时，默认指按以下步骤发布一个 CN 修补版本，并持续跟进到 `DalamudPlugins/pluginmaster.json` 更新成功为止。

1. **确定版本号**：按上面的版本号规则递增第四位，前三位保持不变。若 tag 已存在且需要重新发布，先删除远端和本地 tag 再重打。
2. **更新 `InventoryTools/CHANGELOG.md`**：在文件顶部新增 `## [版本号] - 日期` 小节，内容用中文描述本次改动。CHANGELOG 顶部的版本号必须与 tag 完全一致，否则发布流程会失败。
3. **确认子模块状态**：若改动涉及 `CriticalCommonLib`，先在 fork 的 `zh-cn-translation` 分支提交并推送，再更新本仓库的子模块指针。
4. **提交并推送 `main`**：确认工作区干净、无遗漏文件。
5. **打 tag 并推送**：`git tag -a v版本号 -m "版本号"` 后 `git push origin v版本号`，触发 `release.yml`。
6. **跟进流程直到成功**：用 `gh run list --repo ahjsrhj/InventoryToolsCN` 监控。`release.yml` 构建成功后会自动 dispatch `pr.yml`，由它更新 `ahjsrhj/DalamudPlugins` 的 `pluginmaster.json`。
7. **验证结果**：确认 tag、CHANGELOG 和 `pluginmaster.json` 三处版本号一致，Release 资产 `latest.zip` 存在且下载链接可访问。

注意事项：

- `release.yml` 在 tag 推送时触发，`pr.yml`（更新 pluginmaster.json）由它 dispatch，两者都不监听 `main` 的普通推送。
- `Run Tests` 工作流失败不会阻塞发布。
- 若构建失败，先看 `gh run view <run-id> --log-failed` 定位错误。常见原因是子模块依赖版本落后于主仓库，此时应按「子模块约定」合并上游 `main`。

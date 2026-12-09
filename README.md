# Beat Saber Custom Avatars 插件（简体中文汉化版）
[![GitHub Actions Build Status](https://img.shields.io/github/actions/workflow/status/nicoco007/BeatSaberCustomAvatars/build.yml?branch=main&style=flat-square)](https://github.com/nicoco007/BeatSaberCustomAvatars/actions?query=workflow%3Abuild+branch%3Amain)
[![Latest Release](https://img.shields.io/github/v/release/nicoco007/BeatSaberCustomAvatars?style=flat-square)](https://github.com/nicoco007/BeatSaberCustomAvatars/releases/latest)
[![License](https://img.shields.io/github/license/nicoco007/BeatSaberCustomAvatars?style=flat-square)](https://github.com/nicoco007/BeatSaberCustomAvatars/blob/master/LICENSE.txt)

> 本仓库是 Custom Avatars `v5.4.10`（游戏 1.40.x / BSML 1.12.x）的简体中文汉化版，汉化：super-lsp。
> 插件 `id` 与目录结构保持不变，游戏内菜单名为 **形象**，设置界面标题为「设置」，主界面/设置/校准/追踪器提示全部汉化。
> 下载与安装见 [Releases](https://github.com/super-lsp/BeatSaberCustomAvatars_CN/releases)，安装说明见 [docs/安装说明.md](docs/安装说明.md)。

## 快速开始

安装 Custom Avatars 最简单的方式是使用 [ModAssistant](https://github.com/Assistant/ModAssistant)。最新版本会发布在[上游 releases](https://github.com/nicoco007/BeatSaberCustomAvatars/releases)，几天后进入 ModAssistant。如果你想手动安装（本汉化版），按 [docs/安装说明.md](docs/安装说明.md) 操作即可。

### 全身追踪

全身追踪需要 [OpenXR Tracker Profiles](https://github.com/nicoco007/BeatSaber-ExtraOpenXRFeatures/tree/main/OpenXRTrackerProfiles)（可通过模组管理器安装，或[手动下载安装](https://github.com/nicoco007/BeatSaber-ExtraOpenXRFeatures/releases)），并在 SteamVR 中设置追踪器角色。具体步骤见 [OpenXR Tracker Profiles 说明](https://github.com/nicoco007/BeatSaber-ExtraOpenXRFeatures/tree/main/OpenXRTrackerProfiles#assigning-steamvr-tracker-roles)。

### 制作自己的模型

入门请查看 [BSMG Wiki 的模型指南](https://bsmg.wiki/models/avatars-guide.html)。有问题可以加入 [BSMG Discord](https://discord.gg/beatsabermods)，在 [#pc-3d-modeling](https://discord.com/channels/441805394323439646/468249466865057802) 频道提问。

## 构建

本汉化分支的构建环境与上游略有不同（离线 NuGet、BepInEx publicizer、可选依赖桩），具体步骤见 [docs/汉化说明.md](docs/汉化说明.md)。

如果只是编译上游原版：按上游文档创建 `CustomAvatar.csproj.user` / `CustomAvatar-Editor.csproj.user` 并设置 `BeatSaberDir` 即可。

## 汉化内容

- 3 个 BSML 视图（设置、形象列表、镜子界面）全部文案
- C# 动态文案：菜单「形象」按钮、设置项/悬停提示、调整模式与地面高度选项、校准模式与提示、追踪器状态、加载/加载失败、版本行等
- manifest 标题/描述汉化
- 内置 CJK 字体兜底（BSML 1.12.x 会移除游戏自带中日韩 fallback 字体），单独安装也能正常显示中文

查看 [docs/汉化说明.md](docs/汉化说明.md) 与 [docs/交付证明.md](docs/交付证明.md)。

## 参与贡献

上游原版的构建说明（自动复制 DLL 到游戏目录等）见[上游 README](https://github.com/nicoco007/BeatSaberCustomAvatars#contributing)。

# 编译期参考程序集

## Unity.XR.Hands.stub.dll

Custom Avatars 的源码引用 `Unity.XR.Hands`（可选依赖，提供 OpenXR 手指追踪）。
Oculus/Meta 版游戏不自带该程序集，而上游用私有 BeatSaber 参考程序集构建。

- `Unity.XR.Hands.stub.cs`：仅编译用的最小 API 桩（`XRHandSubsystem`、`XRHand`、`XRHandJoint` 等）。
- `Unity.XR.Hands.stub.dll`：由上面源码编译（net472，引用 UnityEngine.CoreModule / SubsystemsModule），
  构建脚本会把它复制到游戏 `Libs/Unity.XR.Hands.dll` 供编译。
- 运行时：游戏没有 `Unity.XR.Hands` 插件时，Custom Avatars 会按插件 id 检查并自动回退到
  `DevicelessFingerTrackingProvider`，不会加载/执行本桩的类型（桩不应随汉化包发布）。

## OpenVR API

`$(BeatSaberDir)Libs\OpenVR.dll` 来自 `nicoco007/BeatSaber-OpenVR-API` Release（v2.2.3），
已安装到游戏 `Libs/` 与 `Plugins/OpenVR.manifest`（Custom Avatars 的可选依赖）。

using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Util;
using IPA.Utilities.Async;
using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Logger = IPA.Logging.Logger;

namespace CustomAvatar.Utilities
{
    /// <summary>
    /// 中文字体兜底。
    ///
    /// BSML 1.12.x 启动时会把游戏自带的中日韩 fallback 字体从主字体上移除，只补一个不含中文的
    /// Segoe UI，导致插件 UI 里的中文变成方块。这里在系统字体加载完成、主菜单出现后，把 Windows
    /// 自带的中文字体挂到 BSML 主字体的 fallback 链上。任何一步失败只写日志，不影响插件加载。
    /// </summary>
    internal static class CjkFontFallback
    {
        private static readonly string[] kCandidateFamilies =
        {
            "Microsoft YaHei UI",
            "Microsoft YaHei",
            "Microsoft JhengHei UI",
            "SimSun",
        };

        private const int kMaxAttempts = 60;
        private const int kRetryDelayMs = 250;
        private const int kReloadFontsEveryAttempts = 8;

        internal static void Init(Logger logger)
        {
            Task.Run(() => ApplyWhenReadyAsync(logger));
        }

        private static async Task ApplyWhenReadyAsync(Logger logger)
        {
            try
            {
                await MainMenuAwaiter.WaitForMainMenuAsync();
            }
            catch (Exception ex)
            {
                logger?.Warn($"CJK font fallback: 等待主菜单失败：{ex.Message}");
                return;
            }

            // 主菜单刚出现时，插件可能还在后台加载上一次使用的自定义形象/资源包；
            // 此时做系统字体扫描 + 生成 TMP 字体资产会与其并发，导致 Unity 原生崩溃。
            // 因此等启动阶段的资源加载稳定后再扫描系统字体并挂载 fallback。
            await Task.Delay(5000);

            try
            {
                await FontManager.AsyncLoadSystemFonts();
            }
            catch (Exception ex)
            {
                logger?.Warn($"CJK font fallback: 系统字体加载失败：{ex.Message}");
            }

            for (int attempt = 0; attempt < kMaxAttempts; attempt++)
            {
                try
                {
                    int added = await UnityMainThreadTaskScheduler.Factory.StartNew(() => ApplyOnMainThread(logger));
                    if (added > 0)
                    {
                        logger?.Info($"CJK font fallback: 已挂载 {added} 个中文字体到 BSML 主字体");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    logger?.Warn($"CJK font fallback: 应用字体失败：{ex.Message}");
                    return;
                }

                // 其它插件可能也在同时加载字体，隔一会儿重新尝试一次系统字体加载。
                if (attempt > 0 && attempt % kReloadFontsEveryAttempts == 0)
                {
                    try
                    {
                        await FontManager.AsyncLoadSystemFonts();
                    }
                    catch
                    {
                        // 忽略：下一次轮询继续尝试
                    }
                }

                await Task.Delay(kRetryDelayMs);
            }

            logger?.Warn("CJK font fallback: 未能挂载中文字体（可能需要安装微软雅黑，或主字体尚未就绪）");
        }

        /// <summary>必须在主线程调用。返回本次新增/已存在的字体数量。</summary>
        private static int ApplyOnMainThread(Logger logger)
        {
            TMP_FontAsset mainFont = BeatSaberUI.MainTextFont;
            if (mainFont == null)
            {
                return 0;
            }

            var fallbacks = mainFont.fallbackFontAssetTable;
            if (fallbacks == null)
            {
                return 0;
            }

            int added = 0;
            int alreadyPresent = 0;
            foreach (string family in kCandidateFamilies)
            {
                try
                {
                    if (!FontManager.TryGetTMPFontByFamily(family, out TMP_FontAsset font) || font == null)
                    {
                        continue;
                    }

                    // 其它插件可能已经挂过同样的字体，这种情况也算"字体就绪"，不再重试。
                    if (fallbacks.Any(x => x != null && x.name == font.name))
                    {
                        alreadyPresent++;
                        continue;
                    }

                    fallbacks.Add(font);
                    added++;
                }
                catch (Exception ex)
                {
                    logger?.Warn($"CJK font fallback: 加载字体 \"{family}\" 失败：{ex.Message}");
                }
            }

            return added == 0 && alreadyPresent > 0 ? 1 : added;
        }
    }
}

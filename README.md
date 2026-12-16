# 文件查重工具（File Dedup Tool）

[![Release](https://img.shields.io/github/v/release/1416218511/wenjianchazhong?label=release&color=175E70)](https://github.com/1416218511/wenjianchazhong/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/1416218511/wenjianchazhong/total?label=downloads&color=175E70)](https://github.com/1416218511/wenjianchazhong/releases)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%2F%2011-175E70)](https://github.com/1416218511/wenjianchazhong/releases/latest)
[![License](https://img.shields.io/badge/license-see%20LICENSE-5A7683)](LICENSE)

一个免安装的 Windows 单文件查重工具：双击 exe 就能用，不需要安装，也不需要额外运行时（Windows 自带的 .NET Framework 4.x 即可）。

## 下载

到 [**Releases**](https://github.com/1416218511/wenjianchazhong/releases/latest) 页面下载：

| 文件 | 说明 |
| --- | --- |
| `FileDedupTool-1.5.exe` | 成品（368,640 字节 = 仓库根目录的 `文件查重工具（醉清风影视）.exe`），双击即用 |
| `FileDedupTool-1.5-src.zip` | 源码快照：src + build.ps1 + 截图 + LOGO方案 + 文档，解压即可编译 |

不想进 Releases 的话，也可以直接在仓库根目录点 `文件查重工具（醉清风影视）.exe` → Download。

按**文件内容**判断重复，不看文件名、不看后缀；支持相似照片识别，并把每个副本的完整路径列出来，按需删除到回收站或永久删除。

- 当前版本：**1.5**（2026-12-09）
- 平台：Windows（C# / WinForms，`csc.exe` 直接编译，无第三方依赖）
- 作者：醉清风影视制作 · QQ 1416218511 · B 站 32739052

## 界面预览

轻色主题 · 中文，一次实际扫描的结果（52 组 / 141 个文件 / 可释放 87.86 MB），右侧是同组 5 张图并排对比和拍摄参数：

![浅色主题扫描结果](截图/实机_浅色_扫描结果.png)

深色主题 · 英文界面，同一批素材的对比预览（4 张同组图片 + 参数表）：

![深色主题扫描结果](截图/实机_深色英文_扫描结果.png)

| 主界面 | 关于 · 作者区块 |
| --- | --- |
| ![主界面](截图/主界面_1.5.png) | ![关于](截图/关于软件_作者区块.png) |

## 功能概览

- 三级内容查重：大小分桶 → 头 8K + 尾 4K 采样 MD5 → 全文 SHA-256
- 约 380 种扩展名识别（图片 / 视频 / 文档 / 音频 / 压缩包 / 其他），可自定义补充扩展名
- 「全文件扫描」忽略扩展名，按内容哈希比对，改名、改后缀也能查出来
- 「相似图片」：64 位感知哈希 + BK 树检索，缩放 / 旋转 / 重压缩 / 转格式后仍能认出，三档阈值（严格 ≤3 / 标准 ≤6 / 宽松 ≤12）
- 对比预览：一组内最多 4 张缩略图并排，对照分辨率、位深 · 色域、文件大小、拍摄时间、相机、镜头、画面相似度
- 跨目录、跨盘、不同路径的查重天然成立（全局大小桶 + 全局哈希）
- 每组保留规则：最早修改 / 最新修改 / 最短路径 / 分辨率最高
- 回收站删除、永久删除、只读文件处理、CSV 导出、暂停 / 继续 / 取消
- 四套界面皮肤（简约模式 / 白色主题（默认，青灰配色 + 渐变横幅 + 圆角描边卡片）/ 深色主题 / 自定义背景色或背景图 + 毛玻璃半透明），六语言（简 / 繁 / 英 / 日 / 俄 / 韩），字体缩放
- 窗口默认按设计尺寸居中打开、整窗保证落在屏幕可用区域内（小分辨率不铺满），切换皮肤不动窗口大小与位置

## 目录

```
src/                 源码（13 个 .cs + app.ico + app.manifest）
build.ps1            编译脚本（调用系统 csc.exe）
文件查重工具（醉清风影视）.exe   成品，与发布版逐字节一致
截图/                界面截图与编译验证
LOGO方案/            LOGO 设计稿
使用说明.txt         完整使用说明
1.5_功能改动记录.md   改动历史
新作者信息改动记录.md
```

## 编译

需要 .NET Framework 4.x（Windows 10 / 11 自带），**不需要 Visual Studio**。

```powershell
pwsh -File .\build.ps1 -OutName "文件查重工具（醉清风影视）.exe"
```

脚本会调用系统里的 `csc.exe`（`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`）编译 `src\*.cs`。

注意：源码是 **C# 5** 写法（`csc.exe` 的限制）——不能用 `$""` 字符串插值、不能用 `?.`、`nameof` 等 C# 6+ 语法。

`build.ps1` 开头会结束名字含「文件查重」的进程，程序开着时编译会把它关掉。

## 成品校验

| 文件 | 大小 | SHA256 |
| --- | --- | --- |
| 文件查重工具（醉清风影视）.exe | 368,640 字节 | `89046970669B66F3FDBBDFF5522B1D1DF0F40A5F1D8DFAF20A2678283318260A` |

用本仓库 `src` 重新编译，产物同样为 368,640 字节。

## 版本说明

本仓库对应 **顶部菜单 + 青灰横幅** 的界面版本（文件 / 视图 / 语言 / 关于 横排在顶部）。

2026-12-10 之后另有一版把顶部菜单改成左侧 176px 导航栏（扫描 / 视图 / 语言 / 关于，整页切换），增加了 `SideRail.cs`、`RailPages.cs`、`RailPanels.cs` 与 `src/ui_logo.png` 资源，`MainForm.cs` 从 213KB 增长到 232KB。该改版**不在本仓库内**。

## 许可

见 [LICENSE](LICENSE)。

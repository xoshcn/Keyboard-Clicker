# Keyboard Clicker

[中文](README.md) · [English](README.en.md)

Windows 键盘连发工具，软件界面显示名称为 **LF 连发助手**。

## 软件截图

### 主窗口

![Keyboard Clicker 主窗口](docs/main-window.png)

## 下载

- [下载 Keyboard Clicker.exe](./Keyboard%20Clicker.exe)
- [前往 Releases 下载](https://github.com/x787699251/Keyboard-Clicker/releases)
- SHA-256：`6DD7BD8E3A4AE35AFE4BF9C6BA2D84FD49E55A8B0EE71F66BC605AB98E9D9AD3`

## 使用方法

1. 下载并运行 `Keyboard Clicker.exe`。
2. 在“连发按键”区域选择需要连发的键。截图中选中了 `Space / 空格`，也可以使用“输入按键”“全选”或“清空”。
3. 在“连发间隔”区域设置间隔时间，截图中的默认值为 `100 ms`，也可以拖动滑块调整。
4. 确认快捷键后，按 `F8` 或点击“启动”开始连发。
5. 按 `F9` 或点击“停止”结束连发。
6. 如果提示 `F8 被占用，请更换快捷键`，请在“自定义快捷键”中改用其他快捷键。
7. 可以在底部“试打区”先测试选中的按键。启动后按住选定按键即可测试连发效果。

## 界面说明

- `待启动`：当前尚未开始连发。
- `按住键数`：已选择的连发按键数量。
- `连发次数`：当前已经执行的连发次数。
- `自定义快捷键`：修改启动和停止快捷键。

## 文件信息

- 平台：Windows
- 文件版本：2.0.1.0
- 产品名称：`LF 连发助手`
- 原始文件名：`连发助手 2.0 修复版.exe`
- SHA-256：`6DD7BD8E3A4AE35AFE4BF9C6BA2D84FD49E55A8B0EE71F66BC605AB98E9D9AD3`

## 安全提示

请仅从可信来源下载和运行程序。运行前可以使用上面的 SHA-256 值校验文件完整性。本仓库提供编译后的可执行文件，未包含源代码，也未对源代码或运行效果进行独立审计。

[切换到英文说明](README.en.md)

## 源码

仓库中的 [`src/reconstructed/`](src/reconstructed/) 是从 .NET EXE 反编译得到的 C# 重建源码，不是原始项目源码。使用前请先人工复核并测试。

# Keyboard Clicker

[中文](README.md) · [English](README.en.md)

A Windows keyboard auto-clicker utility. The application UI is labeled **LF 连发助手**.

## Screenshot

### Main window

![Keyboard Clicker main window](docs/main-window.png)

## Download

- [Download Keyboard Clicker.exe](./Keyboard%20Clicker.exe)
- [Download from Releases](https://github.com/x787699251/Keyboard-Clicker/releases)
- SHA-256: `6DD7BD8E3A4AE35AFE4BF9C6BA2D84FD49E55A8B0EE71F66BC605AB98E9D9AD3`

## How to use

1. Download and run `Keyboard Clicker.exe`.
2. Select the keys to repeat in the “连发按键” section. The screenshot shows `Space / 空格` selected. You can also use “输入按键” (enter keys), “全选” (select all), or “清空” (clear).
3. Set the repeat interval in “连发间隔”. The screenshot shows the default value `100 ms`. You can also adjust the slider.
4. Confirm the shortcut keys, then press `F8` or click “启动” (Start) to begin.
5. Press `F9` or click “停止” (Stop) to end the repeating action.
6. If the interface says `F8 被占用，请更换快捷键` (F8 is occupied, choose another shortcut), use “自定义快捷键” to choose a different shortcut.
7. You can test selected keys in the “试打区” (test area). After starting, hold the selected key to test the repeating behavior.

## Interface guide

- `待启动` means the tool has not started.
- `按住键数` shows the number of selected repeat keys.
- `连发次数` shows the current repeat count.
- `自定义快捷键` lets you change the start and stop shortcuts.

## File information

- Platform: Windows
- File version: 2.0.1.0
- Product name: `LF 连发助手`
- Original filename: `连发助手 2.0 修复版.exe`
- SHA-256: `6DD7BD8E3A4AE35AFE4BF9C6BA2D84FD49E55A8B0EE71F66BC605AB98E9D9AD3`

## Security notice

Download and run the program only from a trusted source. Use the SHA-256 value above to verify file integrity. This repository provides a compiled executable only. It does not include source code, and the source code or runtime behavior has not been independently audited.

[Switch to Chinese](README.md)

## Source

[`src/reconstructed/`](src/reconstructed/) contains C# source reconstructed from the managed .NET executable. It is not the original project source and should be reviewed and tested before maintenance or rebuilding.

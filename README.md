# INARI: The Seven Daughters Ultrawide Fix

Unofficial ultrawide fix for the INARI: The Seven Daughters Playtest/Demo. Windows 64-bit. Tested on 3440x1440.

## What it does
- Removes the black bars so the game fills your screen
- Sets the game to borderless fullscreen at your desktop resolution
- Scales menus and HUD so they aren't cut off

## Install
1. Download `InariUltrawide-0.5.0.zip` from [Releases](../../releases).
2. Extract it into the game folder (where the game's .exe is).
3. Start the game.

Already using BepInEx 5? Just copy `InariUltrawide.dll` from the zip into `BepInEx\plugins`.

## Uninstall
Delete `BepInEx\plugins\InariUltrawide.dll`.

## Build from source
Install the .NET SDK and BepInEx 5, then run:

```
dotnet build -c Release
```

If the game is installed somewhere else, add `-p:GameDir="your game folder"`.

Includes [BepInEx](https://github.com/BepInEx/BepInEx) 5.4.23.6, licensed under LGPL-2.1.

<img width="3440" height="1440" alt="image" src="https://github.com/user-attachments/assets/a78ecfbf-2a92-4f43-a31a-b7b16dda87bb" />

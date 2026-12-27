# Minecraft Boost

Windows control application + Fabric client mod.

## Target
- Minecraft Java Edition 1.21.11
- Fabric Loader 0.18.1
- Java 21
- Windows 10/11 control app (.NET 8 WPF)

## Six independent switches
1. Повышение FPS
2. Уменьшение лагов
3. Оптимизация чанков
4. Уменьшение частиц
5. Уменьшение нагрузки на графику
6. Оптимизация памяти

The app saves named profiles locally and exports the selected settings to:
`<Minecraft game folder>/config/minecraftboost/settings.json`

The Fabric client mod checks this file periodically and applies supported client-side options. It does not modify worlds, servers, or player data.

## Build
GitHub Actions builds a Windows self-contained app and a Fabric mod JAR. The first build is an integration check; performance gains depend on hardware, drivers, game settings, world and installed mods.

## Install
1. Install Java 21.
2. Install Fabric Loader for Minecraft 1.21.11.
3. Put the mod JAR into the game's `mods` folder.
4. Run the Windows app, select the Minecraft game folder, choose options and save.
5. Launch the Fabric profile.

Back up important worlds before testing new mods.

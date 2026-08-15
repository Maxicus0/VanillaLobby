# VanillaLobby (Lethal Company Mod)

A **BepInEx** plugin for **Lethal Company** that overrides the lobby status on the host's side. It masks the **"modded game"** flag, allowing players to easily find and join your server while you have client-side or even certain host-side mods active.

## How It Works
By default, Lethal Company checks your game client before creating a game server. If BepInEx is detected, `ModdedCheck.GetModdedState()` marks your room as modded, separating you from vanilla players. 

This plugin forces the method to always return a vanilla state (`1`) **specifically when hosting**. Vanilla clients can discover your lobby seamlessly via the public matchmaking board without receiving version mismatch errors.

## Features
- **Host-Side Deception:** Overrides the matchmaking category to Vanilla for your hosted servers.
- **Client-Side Freedom:** Use your favorite UI, performance, or cosmetic mods without losing the vanilla player base.
- **Zero Configuration:** Works completely out of the box with precise BepInEx console logs.

## Installation
1. Ensure you have **BepInEx** installed for Lethal Company.
2. Download or compile `VanillaLobby.dll`.
3. Drop the `VanillaLobby.dll` file into your game directory under `BepInEx/plugins/`.
4. Launch the game and host a server.

## For Developers (Compiling)
The project is target-configured for `.NET Standard 2.1` and `C# 14`. 
All structural dependencies (`Assembly-CSharp.dll`, etc.) are pre-linked inside the local `libs/` folder.

## License
This project is open-source and free to use.

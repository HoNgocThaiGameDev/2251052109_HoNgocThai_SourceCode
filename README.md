# HyperGunner Online Template

> A Unity 2022 LTS template for a top-down, bullet-hell action game with configurable progression, optional online play, and service integrations.

## Overview

HyperGunner Online Template provides a foundation for building an action-survival game in Unity. The project combines a character-driven combat loop, wave-based enemy spawning, runtime upgrades, map progression, menus, rewards, inventory, shop UI, and optional multiplayer/backend features.

The repository is a template rather than a complete live-service game. Several integrations are intentionally configurable or partially implemented so they can be connected to your own backend, Photon Fusion application, monetization providers, and production content.

### Included systems

- Top-down character control, combat, skills, drops, damage, XP, levels, and survival waves.
- Character, map, currency, inventory, quest, shop, battle-pass, coupon, and reward data.
- Main-menu and gameplay UI for mobile and desktop platform variants.
- Local persistence and an interface-based backend layer with offline, WebSocket/SQL, and Firebase-oriented options.
- Optional Photon Fusion lobby, room-code, co-op, and PvP synchronization components.
- Add-ons for daily rewards, global chat, inventory, reward popups, multiplayer, and desktop input.
- Unity IAP and advertising integration points.

## Requirements

- **Unity Editor:** `2022.3.62f3` (the version recorded by this project).
- **Unity Hub:** recommended for opening the project with the matching editor version.
- **Platform SDKs:** only when building for the relevant target platform.
- **Service credentials:** required only after enabling services such as Photon Fusion, a remote backend, ads, or in-app purchases.

## Quick Start

1. Clone the repository.
2. In Unity Hub, add the repository folder and open it with Unity `2022.3.62f3`.
3. Wait for Unity to import assets and resolve packages from `Packages/manifest.json`.
4. Open `Assets/HGO/Res/Scenes/Login.unity` and press Play to inspect the entry flow.
5. Review the **First-Run Checklist** before creating a player build or enabling online services.

## First-Run Checklist

1. **Correct Build Settings scenes.** The committed build-settings asset still points to legacy `Assets/BulletHellTemplate/...` scene paths. Remove those entries and add the current scenes from `Assets/HGO/Res/Scenes/`.
2. **Check `GameInstance`.** Ensure its referenced ScriptableObject data and gameplay/UI prefabs are assigned for the content you want to ship.
3. **Select a backend mode.** The default backend setting is offline. Register and configure exactly one production backend implementation before relying on remote accounts or server-authoritative rewards.
4. **Configure Photon only when needed.** Multiplayer code is compiled behind the `FUSION2` scripting define and needs a valid Photon Fusion configuration.
5. **Configure monetization.** Connect your Unity IAP catalog and ad provider before enabling store or rewarded-ad flows in a release build.
6. **Keep secrets out of source control.** Do not commit production API keys, admin keys, Firebase credentials, Photon app IDs, or store credentials.

## Project Structure

```text
Assets/
├── HGO/
│   ├── Addons/                 Optional feature modules
│   │   ├── DailyRewards/
│   │   ├── GlobalChatRealtime/
│   │   ├── Inventory/
│   │   ├── Multiplayer/
│   │   ├── PCDesktop/
│   │   └── RewardPopup/
│   ├── Core/                   Runtime code and editor tooling
│   │   ├── DataHandler/        Backend abstraction, DTOs, local saves, settings
│   │   ├── Gameplay/           Characters, battle logic, models, skills, stats
│   │   ├── MainMenu/           Lobby and menu flow
│   │   ├── Systems/            Shared game systems
│   │   └── UIElements/         Reusable UI components
│   ├── Res/                    Game content and Unity assets
│   │   ├── GameData/           ScriptableObject configuration data
│   │   ├── Prefabs/            World and gameplay prefabs
│   │   ├── PrefabUI/           UI prefabs
│   │   └── Scenes/             Playable Unity scenes
│   ├── Scripts/AI/             AI-related scripts
│   └── ThirdPartyResources/    Imported art, audio, effects, tools, and samples
├── Photon/                     Embedded Photon Fusion source and assets
├── Plugins/                    Native or managed third-party plugins
├── Resources/                  Unity Resources assets
└── StreamingAssets/            Files copied unchanged to builds

Packages/                       Unity Package Manager manifest and lock file
ProjectSettings/                Unity project and build configuration
```

## Runtime Architecture

| Component | Responsibility |
| --- | --- |
| `GameInstance` | Persistent configuration and runtime data hub. It exposes data for characters, maps, currencies, quests, shops, rewards, battle pass, platform UI, and gameplay prefabs. |
| `GameManager` | High-level session flow. It validates map access, transitions through `LoadingManager`, spawns the selected character, selects the correct gameplay UI, and completes a game session. |
| `GameplayManager` | Core match loop: survival timer, waves, monster spawning, XP and level progression, upgrades/perks, pooling, boss flow, and team spawn points. |
| `BackendManager` | Access point for `IBackendService`. It waits for the backend bootstrap and forwards account, session, and progression operations to the selected implementation. |
| `PlayerSave` | Local persistence for account, character, progression, reward, and monetization-related state. |
| `LoadingManager` | Scene-loading and transition layer used by the game flow. |
| `FusionLobbyManager` | Photon Fusion lobby, room creation/joining, and match startup when Fusion is enabled. |

The typical gameplay flow is:

```text
Login / Home
  -> select character and map
  -> GameManager validates map access
  -> LoadingManager loads the selected arena
  -> GameManager spawns the character and gameplay UI
  -> GameplayManager runs waves, combat, XP, and upgrades
  -> GameManager finalizes the session and submits results through BackendManager
```

## Scenes

The current playable scene assets are located in `Assets/HGO/Res/Scenes/`:

- `Login.unity` — entry and authentication flow.
- `Home.unity` — main menu and navigation hub.
- `MapArena1.unity` through `MapArena4.unity` — arena gameplay maps.
- `PVPArenaBR.unity` and `PVPArena2.unity` — PvP-oriented arena scenes.
- `MapArena1 2.unity` — a separate scene asset that should be reviewed before inclusion in a shipping build.

### Important build-settings note

`ProjectSettings/EditorBuildSettings.asset` currently contains old scene paths under `Assets/BulletHellTemplate/Res/Scenes/`. These are not the current HGO scene locations. Before building:

1. Open **File > Build Settings** in Unity.
2. Remove the legacy `BulletHellTemplate` scene entries.
3. Add the required scenes from `Assets/HGO/Res/Scenes/`.
4. Keep `Login.unity` first if it is your intended application entry scene.

Photon Fusion session startup looks up scenes by name through Unity build settings, so this step is also required for Fusion matches to load correctly.

## Content and Data

Most game configuration lives under `Assets/HGO/Res/GameData/`. These assets allow designers to change content without editing the main runtime code. The data set includes:

- Character definitions and character-facing data.
- Currencies and IAP currency items.
- Maps and map progression information.
- Skills, skill perks, stats, and stat perks.
- Quests, coupons, shop entries, and battle-pass items.
- Icons, frames, elemental types, and reward-related content.

When adding a new character, map, item, skill, or reward, create or update the corresponding data asset first, then verify that it is referenced by `GameInstance` and the relevant UI or gameplay prefab.

## Backend and Persistence

The backend layer is designed around `IBackendService` and dependency injection through VContainer.

- `BackendSettings` exposes backend choices: `Offline`, `WebSocketSql`, and `Firebase`.
- The template defaults to **Offline**, which is appropriate for local development and template exploration.
- `BackendLifetimeScope` is responsible for registering the concrete backend service. Register one implementation for the environment being built.
- The WebSocket/SQL path is intended to work with a compatible Colyseus-style service and requires your own server URL and admin configuration.
- Local save code is organized by responsibility under `PlayerSave` partial files for account, characters, progress, rewards, and monetization.

### Firebase status

Firebase-related code exists in the project, but the implementation in `FirebaseManager` is currently commented out. Firebase is not active in this template until you restore or replace that integration, install the required SDKs, and provide your own project configuration.

### Backend security

`BackendSettings` includes development-oriented backend values, including an admin API key placeholder. Treat all backend URLs, admin keys, tokens, and credentials as environment-specific secrets. Do not embed production admin credentials in a client build or commit them to this repository.

## Multiplayer with Photon Fusion

Photon Fusion is included under `Assets/Photon/`, while the game-specific integration is in `Assets/HGO/Addons/Multiplayer/` and the lobby code under `Assets/HGO/Core/MainMenu/Lobby/`.

Multiplayer functionality is conditionally compiled with `#if FUSION2`. To enable it:

1. Install/configure a compatible Photon Fusion 2 setup.
2. Add the `FUSION2` scripting define for the intended target platforms.
3. Configure the Photon application settings and test room creation/joining.
4. Verify all gameplay scenes used by Fusion are present in Build Settings.

The lobby manager uses Fusion Shared Mode, supports room-code creation/joining, and currently targets the Asia region in code. The co-op synchronization prefab is configured around a small player session, while PvP synchronization is handled by separate `PvpSync` and `GameplaySync` components. Adjust region, capacity, match rules, and validation for your production requirements.

## Add-ons

| Add-on | Purpose |
| --- | --- |
| `DailyRewards` | Daily reward state and presentation. |
| `GlobalChatRealtime` | Real-time global chat UI and manager integration point. |
| `Inventory` | Inventory-related UI and gameplay support. |
| `Multiplayer` | Fusion-facing gameplay and PvP synchronization scripts. |
| `PCDesktop` | Desktop-specific input and UI support. |
| `RewardPopup` | Reusable reward display flow. |

## Monetization

The project includes Unity Purchasing and runtime hooks for store and advertising flows:

- `IAPManager` and store UI classes handle in-app-purchase integration points.
- `GameAdsManager`, `MonetizationManager`, and `WatchAdButton` provide advertising and rewarded-ad entry points.
- `CustomFakeStoreUI` can be useful for local or development testing.

Provider configuration, store products, receipt validation, regional pricing, and live operational rules remain your responsibility before release.

## Development Workflow

1. **Start with data.** Define characters, maps, items, rewards, skills, and currencies under `Res/GameData`.
2. **Wire content into `GameInstance`.** Ensure the runtime data hub references the assets and prefabs that should be available.
3. **Test the scene flow.** Run from `Login`, enter `Home`, start a map, and verify return/end-game behavior.
4. **Add services deliberately.** Enable only one backend implementation, then configure Fusion, chat, ads, or IAP as needed.
5. **Validate builds.** Confirm Build Settings scene paths, platform-specific UI, scripting defines, and provider credentials before each target build.

## Important Files

| File or folder | Why it matters |
| --- | --- |
| `ProjectSettings/ProjectVersion.txt` | Records the Unity editor version required by the project. |
| `Packages/manifest.json` | Lists Unity Package Manager dependencies, including AI Navigation, Input System, URP, Purchasing, and VContainer-related dependencies. |
| `ProjectSettings/EditorBuildSettings.asset` | Defines scenes included in builds; review and correct the currently stale scene paths. |
| `Assets/HGO/Core/GameInstance.cs` | Central runtime data/configuration singleton. |
| `Assets/HGO/Core/GameManager.cs` | Controls map launch, player spawning, game completion, and result submission. |
| `Assets/HGO/Core/Gameplay/GameplayManager.cs` | Owns the primary survival, spawning, wave, XP, and upgrade loop. |
| `Assets/HGO/Core/DataHandler/BackendManager.cs` | Global facade for the selected backend service. |
| `Assets/HGO/Core/DataHandler/Settings/BackendSettings.cs` | Backend mode and backend connection configuration. |
| `Assets/HGO/Core/DataHandler/BackendLifetimeScope.cs` | VContainer registration point for backend service implementations. |
| `Assets/HGO/Core/MainMenu/Lobby/FusionLobbyManager.cs` | Fusion lobby and room lifecycle. |
| `Assets/HGO/Res/Scenes/` | Current Unity scene assets for login, home, PvE, and PvP. |
| `Assets/HGO/Res/GameData/` | ScriptableObject-driven game content and balancing data. |

## Current Template Limitations

- Build Settings needs updating to point at the current `Assets/HGO/Res/Scenes/` paths.
- Firebase code is present but disabled/commented out.
- Fusion features require the `FUSION2` define and a configured Photon application.
- PvP-related code is marked as work in progress in the gameplay layer.
- Live backend, billing, ads, chat moderation, account security, and production telemetry need project-specific implementation and testing.

## Repository Hygiene

Before publishing or sharing a build, verify that the repository does not contain:

- Production API keys, database/admin keys, service-account files, or private certificates.
- Personal test accounts, exported user data, or build artifacts.
- Platform store credentials or unencrypted provider configuration files.

Use ignored local configuration files or your CI/CD secret store for sensitive values.

# Leaderboard Feature — Test Solution Overview

This solution demonstrates a clean architecture approach, modularity, and safe async operations for UI and data management in Unity.

## Key Points

- `SimplePopupsManager` interacts with popup controllers, not views or prefabs directly.
- Popup prefabs are instantiated via a factory using Addressables.
- Popups follow the MVC pattern:
    - **Controller**: encapsulates logic.
    - **View**: remains passive.
- Common popup behavior (e.g., open/close animations) is centralized in a base popup class.
- Leaderboard data is managed by a dedicated service for reading and writing `Leaderboard.json`.
- Image loading and caching are handled by a separate service behind an abstraction.
- All interactions use interfaces, enabling easy replacement of implementations.
- Settings and configs are injected, not hardcoded.

## Popups Architecture

- **Controller-first API**: The manager requests controllers; the factory resolves and spawns the view prefab using Addressables, then wires it to the controller.
- **MVC Split**:
    - **Model**: Data/state per popup.
    - **View**: `MonoBehaviour` prefab, visuals only.
    - **Controller**: Orchestration, user actions, lifecycle, async operations.
- **Base Popup Class**: Centralizes transitions, input locks, and close rules.

## Services

### Leaderboard Service

- Handles file I/O with `Leaderboard.json` (load, parse, validate, save).
- Exposed via an interface for mockable or remote implementations.

### Image Loader and Cache

- Exposed via `IAsyncImageLoader` for decoupling.
- Uses `UnityWebRequest` for async downloads and returns a fallback sprite on errors.
- Supports cancellation to prevent race conditions during fast list updates.
- Pluggable cache strategy to avoid duplicate downloads and reuse sprites.

## Leaderboard UI Specifics

- Each item loads avatars asynchronously with cancellation to avoid late assignment.
- On update, the previous request is canceled and disposed; on destroy, it is also canceled and disposed.
- Errors and cancellations do not spam logs; a fallback sprite is used when needed.

## Dependency Injection and Abstractions

- Interfaces for popups, factories, services, and loaders allow swapping implementations.
- Zenject (or similar DI framework) wires configurations, services, and controllers at startup.
- Settings are provided via injected configs or `ScriptableObject`s.

## Extensibility

To add a new popup:

1. Create a view prefab and mark it as Addressable.
2. Implement a controller that derives from the base popup.
3. Register the controller and Addressable key in the factory.
4. Replace any service by binding a new implementation to the existing interface.

## Notable Files

- `Assets/Scripts/Features/Leaderboard/README.md` — this document.
- `Assets/Scripts/Helpers/ImageLoader/IAsyncImageLoader.cs` — image loading abstraction and implementation entry point.
- `Assets/Scripts/Leaderboard/LeaderboardItem.cs` — per-item image loading with cancellation.

## Runtime Behavior

- Popups are requested by type, created via Addressables, and controlled via controllers.
- Leaderboard data flows from `Leaderboard.json` through the service to the UI.
- Avatars are downloaded asynchronously, canceled when no longer needed, and fall back gracefully.
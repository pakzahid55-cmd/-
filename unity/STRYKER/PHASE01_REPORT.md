# STRYKER — PHASE 01 implementation report

## Status

**Phase 01 is not complete and is not a polished production lobby.** This change adds a testable source-level foundation for the 3D main lobby and waiting area. Unity Editor, Play Mode, Android build, device testing, and real multiplayer are still required.

The existing `Assets/Scenes/Main.unity` bot-combat prototype and the approved character images were preserved. Phase 01 is implemented under `Assets/STRYKER/Phase01/` and does not replace the old combat scene.

## Added project files

### Scenes

- `Assets/STRYKER/Phase01/Scenes/MainLobby.unity`
- `Assets/STRYKER/Phase01/Scenes/WaitingArea.unity`
- Both scenes are enabled in `ProjectSettings/EditorBuildSettings.asset`.
- `Assets/Scenes/Main.unity` remains available for the existing local bot match.

The Phase 01 scenes contain their scene controllers. Geometry, lighting, materials, and UI are created by modular runtime builders when Play Mode starts.

### Modular C# scripts

- `Phase01Session.cs`: persistent roster, selected character, profile, mode, and scene state.
- `Phase01SceneRouter.cs`: MainLobby/WaitingArea navigation.
- `Phase01MainLobbyController.cs`: lobby scene owner.
- `Phase01EnvironmentBuilder.cs`: actual 3D plaza, buildings, tower, signs, palms, water, screens, skyline, clouds, lights, colliders, LOD groups, and occlusion-area integration points.
- `Phase01CharacterPreviewController.cs`: full-body preview, character switching, and inspection rotation.
- `Phase01LobbyCharacterController.cs`: lobby-facing character selection and inspection commands.
- `Phase01CharacterPresentation.cs`: idle/breathing presentation, face details, and a weapon anchor attached to the right-hand arm pivot.
- `Phase01LobbyCameraController.cs`: mouse/touch orbit and inspection camera.
- `Phase01UIFactory.cs` and `Phase01LobbyUIManager.cs`: responsive uGUI top/left/right/bottom navigation, START, information panels, settings, and loadout actions.
- `Phase01GameModeSelectionManager.cs`: SOLO/DUO/SQUAD selection and matchmaking boundary.
- `Phase01WaitingAreaController.cs`: waiting scene, local player, and provider-driven remote avatar lifecycle.
- `Phase01WaitingPlayerController.cs`: walk, run, jump, collision movement, and touch input.
- `Phase01WaitingAreaManager.cs`: countdown, team, ready, connection, and player-count UI.
- `Phase01PlayerSpawnManager.cs`: deterministic spawn locations.
- `Phase01MultiplayerBridge.cs`: explicit provider integration events; it does not invent remote players.
- `Phase01ObjectPool.cs`: reuse of remote avatar objects.
- `Phase01MaterialLibrary.cs` and `Phase01PerformanceSettings.cs`: shared URP materials and mobile quality defaults.

### Original materials and textures

- `Assets/STRYKER/Phase01/Resources/Materials/`
- `Assets/STRYKER/Phase01/Resources/Textures/`
- Plaza, facade, screen, and water textures are original generated assets, not Free Fire assets.
- Texture importer metadata specifies mipmaps and texture compression settings for mobile import.

## Functional behavior

- KAIDEN and LIANA can be selected with the other preserved roster entries.
- The character preview can be rotated with UI buttons or by dragging the right side of the 3D view.
- START opens SOLO/DUO/SQUAD selection.
- Confirm matchmaking does **not** report success without a connected provider. It displays `FUSION SDK + APP ID REQUIRED` when Fusion is unavailable.
- `LOCAL WAITING PREVIEW` is an explicitly labelled offline preview, not matchmaking.
- The waiting area supports local walking/running/jumping and camera rotation.
- Remote avatars are created only after a real provider calls `Phase01MultiplayerBridge.RegisterRemotePlayer`.
- Backend-only UI sections display integration-point messages instead of pretending to be connected.

## Static validation performed in this workspace

| Check | Result |
| --- | --- |
| Tree-sitter C# syntax parse | PASS — 31 C# files, 0 parse failures |
| Asset GUID uniqueness | PASS — 66 GUIDs, 0 duplicates |
| MainLobby/WaitingArea Build Settings references | PASS |
| Scene controller script references | PASS |
| Packages JSON and AndroidManifest XML | PASS |
| Texture and approved portrait dimensions | PASS |
| `git diff --check` | PASS |

These are static/source checks only. They do not prove Unity compilation, scene validity after import, rendering, collisions, input, or performance.

## Unity/device tests still required

All of the following are **NOT RUN** because this environment has no Unity Editor, .NET/Mono compiler, Java/Android toolchain, or Android device:

1. Open `MainLobby.unity` in Unity 2022.3.45f1 and resolve package/import errors.
2. Enter Play Mode and inspect the 3D lobby, lighting, shadows, materials, and character ground contact.
3. Test KAIDEN/LIANA switching, rotation, idle animation, and weapon attachment visually.
4. Test every navigation button and responsive layouts on phone aspect ratios.
5. Test SOLO/DUO/SQUAD selection and the unavailable-matchmaking message.
6. Open `WaitingArea.unity` through the explicit local preview and test walking, running, jumping, collisions, camera rotation, and UI buttons.
7. Bake occlusion culling after the environment is serialized in an editor scene; runtime-created `OcclusionArea` components alone do not constitute a baked occlusion system.
8. Profile Android CPU/GPU, memory, draw calls, and frame time. A stable 60 FPS target has not been validated.
9. Build and test an Android APK.

## Missing external assets and dependencies

- Rigged, animated full-body FBX characters with the final approved outfits, faces, hair, and natural animation clips. The current full-body models are procedural primitive-based placeholders, not premium production character models.
- Final high-detail environment art, vegetation meshes, texture sets, and optimization profiles if the procedural blockout is to become production art.
- Unity 2022.3.45f1 with URP 14.0.11 and Android Build Support.
- Android SDK/NDK/JDK and a physical/test device for APK and performance validation.
- Photon Fusion 2 SDK, a Photon account/App ID, and a real provider implementation for matchmaking and player synchronization.
- A baked occlusion-culling setup and final Android rendering/quality configuration.

No aircraft deployment, island combat, or new weapon system was added in Phase 01.

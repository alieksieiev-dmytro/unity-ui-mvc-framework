# Unity UI MVC Framework

A Unity package for managing game UI with the **Model–View–Controller** pattern and **Zenject** dependency injection. It handles a persistent UI root, cached screens, passive or interactive HUDs, a window stack with focus restoration, and scoped screen lifetimes. Each game only writes its own screens.

Package: `com.alieksieiev.ui` · Version: **0.2.0** · Namespace: `UI`

## Features

- **MVC screens.** Each screen is a plain C# controller with a typed model and a view prefab. Zenject creates and injects all three.
- **HUDs and windows.** HUDs are passive by default and can opt in to input. Windows stack on top, and the top window receives **Cancel**.
- **Modal and side-by-side windows.** A modal window (the default) blocks every window and HUD below it. Windows that aren't modal receive input together, such as a shop next to an inventory.
- **Caching.** A screen is created on first open and reused afterwards. Reopening a closed screen resets its model.
- **Focus restoration.** When the top window closes, the window below gets its previous selection back.
- **Scoped lifetimes.** Screens registered globally (ProjectContext) survive scene changes. Screens registered per scene (SceneContext) are cleaned up when the scene unloads.
- **Persistent root.** One UI root with its own EventSystem lives under Zenject's ProjectContext.
- **UI input isolation.** The framework uses its own copy of the game's UI action map and never touches gameplay input.
- **Decoupled gameplay.** `WindowStackChanged` and `HasOpenWindows` let the game decide what happens when a window opens (pause, show the cursor, block player input).

## Requirements

- Unity **6000.0.58f2** (the supported baseline)
- uGUI 2.0.0 and Input System 1.14.2 (installed automatically as dependencies)
- **Zenject 9.2.0** (Extenject), installed separately by the game

## Installation

1. Install Zenject in your project if it isn't there yet.
2. Add the package to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.alieksieiev.ui": "https://github.com/alieksieiev-dmytro/unity-ui-mvc-framework.git?path=/Packages/com.alieksieiev.ui#v0.2.0"
  }
}
```

3. Add `UIFrameworkInstaller` to your `ProjectContext` prefab. Assign the package's `UIRoot` prefab and your game's Input Actions asset, which needs a `UI` action map.

The [setup guide](Packages/com.alieksieiev.ui/Documentation~/GettingStarted.md) covers every step in detail, including scene scopes, required input actions and troubleshooting.

## Quick start

Define a model, a view and a controller:

```csharp
using UI;

public class PauseModel : IUIScreenModel
{
    public void Reset() { }
}

public class PauseView : UIWindowView { }

public class PauseController : UIWindowController
{
    public PauseController(PauseModel model, PauseView view) : base(model, view) { }

    protected override void OnOpen()  { /* subscribe to game events */ }
    protected override void OnClose() { /* unsubscribe */ }

    public override void HandleCancel() => RequestClose();
}
```

Register it once, then open it from anywhere:

```csharp
// In a startup service that receives UIScreenScope by injection
screens.RegisterWindow<PauseModel, PauseView, PauseController>(pausePrefab);

// Anywhere that receives IUIService by injection
ui.Open<PauseController>();
ui.Close<PauseController>();
```

For screens that belong to one scene, call `UISceneInstaller.Install(Container)` in that scene's installer and register them there. They are cleaned up automatically when the scene ends.

## API overview

| Type | Purpose |
|---|---|
| `IUIService` | `Open`, `Close` and `IsOpen` for screens; `HasOpenWindows` and the `WindowStackChanged` event |
| `UIScreenScope` | Registers HUDs and windows for a project or scene scope |
| `UIHudController` / `UIHudView` | Base classes for HUDs, passive unless **Is Interactive** is on |
| `UIWindowController` / `UIWindowView` | Base classes for stacked windows, modal unless **Is Modal** is off |
| `IUIScreenModel` | A screen model; `Reset()` runs whenever a closed screen reopens |
| `UIFrameworkInstaller` | Installs the persistent root (on ProjectContext) |
| `UISceneInstaller` | Creates a scene-local screen scope |

## Limitations

- Canvas-based uGUI only. UI Toolkit isn't supported.
- One controller instance per controller type across the application.
- No runtime key rebinding or per-player device ownership yet.

## Background

I extracted this framework from one of my own games in development, so that other projects can reuse the same UI layer instead of rebuilding screen management each time.

## License

© 2026 Dmytro Alieksieiev. All rights reserved. See [LICENSE](Packages/com.alieksieiev.ui/LICENSE.md). Zenject keeps its own license.

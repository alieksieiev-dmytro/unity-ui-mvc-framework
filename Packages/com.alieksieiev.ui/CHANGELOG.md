# Changelog

## 0.2.0 - 2026-12-18

- Add **Is Interactive** to `UIHudView`. Interactive HUDs receive pointer and navigation input; HUDs stay passive by default.
- Add **Is Modal** to `UIWindowView`. Windows that aren't modal receive input together and don't need a background; windows stay modal by default.
- Block interactive HUDs and lower windows while a modal window is open above them.
- Remember the selection in the window that owns it, so it is restored when that window becomes the top one.
- Add edit-mode tests for screen interaction.

**Breaking:** the UI root now requires a `GraphicRaycaster`, so overlapping screens receive clicks in draw order. The supplied `UIRoot` prefab and its variants already have one; add it to any root prefab built from scratch.

## 0.1.0 - 2026-10-26

- Extract the MVC screen framework into its own assembly and namespace `UI`.
- Install a persistent UI root through Zenject ProjectContext.
- Add project and scene screen-registration scopes with deterministic cleanup.
- Preserve controller-type screen operations, caching, model resets, passive HUDs, window stacking, selection restoration, and top-window Cancel routing.
- Isolate UI input in an owned runtime action map and keep gameplay control policy in the consuming game.
- Include the root prefab and installation and maintenance documentation. Input-action assets are supplied by the consuming game.
- Keep Zenject as a separately managed project prerequisite; exclude its implementation from the framework repository.

Initial local preparation; publication and Unity runtime verification are separate.

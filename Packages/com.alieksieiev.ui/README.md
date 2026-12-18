# UI MVC Framework

Unity package `com.alieksieiev.ui`, version `0.2.0`. Namespace: `UI`. Runtime assembly: `Alieksieiev.UI`.

The framework manages a persistent UI root, cached MVC screens, passive or interactive HUDs, modal and side-by-side windows, selection and UI input. Each screen belongs to a project or scene scope. Scene screens are destroyed when their scope ends; global screens survive scene changes.

**Requirements:** Unity 6000.0.58f2 (the supported baseline), uGUI 2.0.0, Input System 1.14.2, and Zenject 9.2.0 installed separately by the game. The package doesn't include Zenject.

Input-action assets belong to each game. Assign a game-owned actions asset with the required `UI` map to `UIFrameworkInstaller`. The package doesn't include an `.inputactions` asset, demo screens or sample scenes.

Read the [setup and maintenance guide](Documentation~/GettingStarted.md) before installing it or migrating an existing game.

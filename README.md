# AnimationDecorator

Editor-only tools for the Unity Animator. Requires Unity 2022.3 or newer. It has no runtime components or dependencies on other Decorator packages.

## Installation

Add the [VPM repository](https://vrclearn.github.io/AnimationDecorator/) to VCC or ALCOMD3 and install AnimationDecorator. You can also import the .unitypackage from [GitHub Releases](https://github.com/VRCLearn/AnimationDecorator/releases/latest).

The VPM manifest requires VRCIcons 1.0.0 or later. Local installation through Unity Package Manager works without it.

In Unity Package Manager choose **Add package from disk** and select this repository’s `package.json`.

Open **Tools → UnityDecorator → AnimationDecorator → Settings** or select **UnityDecorator → AnimationDecorator** in Preferences. The same Tools submenu offers **Language** for the suite and **Restore Default Settings** for AnimationDecorator only.

## Animator parameters

The **Parameters** tab shows Float, Int, Bool or Trigger in the unused space before each value control. Labels hide while renaming or when the name needs the space. Names and controls keep their native positions. The labels follow filtered results and do not modify the Animator Controller.

**Animator → Show Parameter Types** is enabled by default in AnimationDecorator preferences. Turn it off to restore the native layout. This per-project preference is stored in `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`.

## Layers and conditions

Click a layer row first. F2 starts Unity’s rename field. Ctrl+C copies the selected layer, Ctrl+V appends it to the current controller, and Ctrl+D creates a duplicate. On macOS use Command for the clipboard shortcuts. Switch controllers between copy and paste to transfer a layer. The clipboard refers to the source layer until you paste. Keep it available and do not rename it before pasting.

Layer copies own their state machines, states, transitions, behaviours and blend trees. They share animation clips and avatar masks. Missing parameters referenced by transition conditions, active state controls and blend trees are added with their original defaults. Parameters referenced only from custom scripts are outside this scan. Existing names retain their target values and types. Check the Console for a warning if types differ and review those conditions. Synchronized layers cannot be copied independently. Each paste or duplicate is one undo step.

The Animator + button sets new layer weights to 1 by default. The list reveals new parameters and layers as well as edited layers. Changing a condition parameter keeps its comparison mode if the new type supports it. Each of these actions has a separate preference.

## State labels

Each state shows its name above its motion. The icon identifies a clip or blend tree and a loop icon follows looping clips. Unassigned motions read None. WD (Write Defaults), B (behaviour), S (speed parameter) and M (motion time parameter) are dimmed when inactive. Hold Alt to reveal applicable labels that are turned off in preferences.

## Canvas

The custom grid is enabled by default. Turn off **Canvas → Custom Grid** to use the native Unity grid. In **Canvas**, customize the background, major and minor lines, node text, selection outline and node fills by category. Each major interval is divided into equal snap steps. Dragging snaps to the grid by default. Hold Ctrl to invert the current snapping preference. Press and release Alt + left click on the same node to open the palette. Dragging or adding Shift, Ctrl or Cmd cancels the gesture. Hover over a swatch to preview it, click to apply, or use the reset tile to return to the category color. Use + to add a shared swatch, then click it to apply. Right-click a custom swatch to remove it without changing existing node, folder or object colors.

Individual colors are stored in `UserSettings/UnityDecorator/AnimationDecorator.Data.asset`. The shared swatches and recent color use `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. Restoring preferences leaves personal colors, the shared palette and the series language intact. Display options do not write to controller assets.

## License

Choose [MIT or Apache-2.0](LICENSE.md). The [series logo](Documentation~/UnityDecorator.svg) is included as an SVG source file.

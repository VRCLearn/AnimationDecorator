# AnimationDecorator

<a href="https://github.com/VRCLearn/UnityDecorator"><img src="https://raw.githubusercontent.com/VRCLearn/AnimationDecorator/main/Packages/com.vrclearn.animationdecorator/Documentation~/UnityDecorator.svg" align="right" width="84" height="60" alt="UnityDecorator"></a>

[![Latest release](https://img.shields.io/github/v/release/VRCLearn/AnimationDecorator?color=e87575)](https://github.com/VRCLearn/AnimationDecorator/releases/latest)
![Unity 2022.3 or newer](https://img.shields.io/badge/Unity-2022.3%2B-555555)
[![MIT or Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-555555)](LICENSE.md)
[![Install via VPM](https://img.shields.io/badge/VPM-Install-e87575)](https://vrclearn.github.io/AnimationDecorator/)

Enhance the Unity Animator with parameter types, layer editing, state labels, node colors and grid controls.

## Features

- Read parameter types and state details directly in the Animator.
- Copy layers between controllers and preserve compatible transition conditions.
- Customize node colors, grid spacing and snapping.

## Requirements

Unity **2022.3 or newer**. AnimationDecorator runs only in the Unity Editor. Install one copy per project.

## Installation

### VPM

Open the [VPM repository](https://vrclearn.github.io/AnimationDecorator/), add it to VCC or ALCOMD3, then install **AnimationDecorator**. To add the repository manually, use `https://vrclearn.github.io/AnimationDecorator/index.json`.

VPM also installs [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 or later.

### Unity Package Manager

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/AnimationDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/AnimationDecorator.git?path=/Packages/com.vrclearn.animationdecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.animationdecorator/package.json`.

### UnityPackage

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/AnimationDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/AnimationDecorator`.

**UPM and UnityPackage** do not install VPM dependencies. This tool works independently of the other Decorator packages and VRCIcons.

## Getting Started

Open **Tools → UnityDecorator → AnimationDecorator → Settings** or select **UnityDecorator → AnimationDecorator** in Preferences.

Open an Animator Controller and Alt-click a state to try a node color.

## Usage

### Animator parameters

The **Parameters** tab shows Float, Int, Bool or Trigger in the unused space before each value control. Labels hide while renaming or when the name needs the space. Names and controls keep their native positions. The labels follow filtered results and do not modify the Animator Controller.

**Animator → Show Parameter Types** is enabled by default in AnimationDecorator preferences. Turn it off to restore the native layout.

### Layers and conditions

Click a layer row first. F2 starts Unity’s rename field. Ctrl+C copies the selected layer, Ctrl+V appends it to the current controller, and Ctrl+D creates a duplicate. On macOS use Command for the clipboard shortcuts. Use F2 without modifiers. Adding Shift or Alt leaves shortcuts to Unity. Switch controllers between copy and paste to transfer a layer. The clipboard refers to the source layer until you paste. Keep it available and do not rename it before pasting.

Layer copies own their state machines, states, transitions, behaviours and blend trees. They share animation clips and avatar masks. Missing parameters referenced by transition conditions, active state controls and blend trees are added with their original defaults. Parameters referenced only from custom scripts are outside this scan. Existing names retain their target values and types. Check the Console for a warning if types differ and review those conditions. Synchronized layers cannot be copied independently. Each paste or duplicate is one undo step.

The Animator + button sets new layer weights to 1 by default. The list reveals new parameters and layers as well as edited layers. Changing a condition parameter keeps its comparison mode if the new type supports it. Each of these actions has a separate preference.

### State labels

Each state shows its name above its motion. The icon identifies a clip or blend tree and a loop icon follows looping clips. Unassigned motions read None. WD (Write Defaults), B (behaviour), S (speed parameter) and M (motion time parameter) are dimmed when inactive. Hold Alt to reveal applicable labels that are turned off in preferences.

### Canvas

The custom grid is enabled by default. Turn off **Canvas → Custom Grid** to use the native Unity grid. In **Canvas**, customize the background, major and minor lines, node text, selection outline and node fills by category. Each major interval is divided into equal snap steps. Dragging snaps to the grid by default. Hold Ctrl to invert the current snapping preference. Press and release Alt + left click on the same node to open the palette. Dragging or adding Shift, Ctrl or Cmd cancels the gesture. Hover over a swatch to preview it, click to apply, or use the reset tile to return to the category color. Use + to add a shared swatch, then click it to apply. Right-click a custom swatch to remove it without changing existing node, folder or object colors.

## Preferences and Data

Display preferences are stored in `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`.

Individual colors are stored in `UserSettings/UnityDecorator/AnimationDecorator.Data.asset`. Undo and Redo affect the node color. Editing shared swatches or choosing a recent color does not add an Undo step. Swatches and the last selected color are shared with HierarchyDecorator and ProjectDecorator in `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. Restoring preferences leaves personal colors, the shared palette and the series language intact. Display options do not write to controller assets.

> **Mixed versions**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0 and AnimationDecorator 1.0.0 record the entire palette in Undo. Undoing one of those older steps can also remove swatches or icons added afterward by an updated tool. For predictable Undo behavior, update all installed tools that share the palette before editing it.

## UnityDecorator Suite

| Package | Purpose |
| --- | --- |
| [UnityDecorator](https://github.com/VRCLearn/UnityDecorator) | Suite installation, shared preferences and Scene view MSAA |
| **[AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator)** | Animator layers, state labels and node colors |
| [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) | Hierarchy controls, bookmarks and tree guides |
| [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) | Component tools, bookmarks and Play Mode edits |
| [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) | Folder colors, icons and navigation |

[VRCIcons](https://github.com/VRCLearn/VRCIcons) is a companion icon library for VRChat and Modular Avatar.

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md). See [LICENSE.md](LICENSE.md) for the license declaration and [NOTICE.md](NOTICE.md) for the scope of the grant.

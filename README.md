<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="Packages/com.vrclearn.animationdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <strong>English</strong> &nbsp; · &nbsp; <a href="docs/README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="docs/README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="docs/README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="docs/assets/demos/en-US/overview.svg" width="100%" alt="AnimationDecorator · Parameter types and state labels. Node colors and grid snapping."></h1>

<p align="center">
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
  <a href="https://github.com/VRCLearn/AnimationDecorator/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="https://vrclearn.github.io/AnimationDecorator/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; Editor only &nbsp; · &nbsp; <a href="#installation">Installation</a> &nbsp; · &nbsp; <a href="#usage">User guide</a></p>

## Features

### Parameter types

Open **Parameters** to see Float, Int, Bool or Trigger beside each value. Labels follow search results and hide when space is tight.

<p align="center"><img src="docs/assets/demos/en-US/parameters.svg" alt="Parameter types"></p>

### State labels

Read the motion name, clip or blend tree icon and loop status on each state. Hold **Alt** to reveal hidden labels.

<p align="center"><img src="docs/assets/demos/en-US/states.svg" alt="State labels"></p>

### Node colors

**Alt-click a node** to open its palette. Hover to preview, then click a swatch to apply it. The reset tile restores the category color.

<p align="center"><img src="docs/assets/demos/en-US/colors.svg" alt="Node colors"></p>

## Installation

Requires **Unity 2022.3 or newer**. Install once per project. The tools run only in the Editor.

### Install via Git

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/AnimationDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/AnimationDecorator.git?path=/Packages/com.vrclearn.animationdecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.animationdecorator/package.json`.

### VPM & UnityPackage

**Using VCC or ALCOMD3?** [Add the VPM repository](https://vrclearn.github.io/AnimationDecorator/), then install **AnimationDecorator** in your project. VPM includes [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 or later.

<details>
<summary><strong>Manual VPM repository URL</strong></summary>

Copy this URL into your package manager.

```text
https://vrclearn.github.io/AnimationDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage · direct download</strong></summary>

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/AnimationDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/AnimationDecorator`.

</details>

**UPM and UnityPackage** do not install VPM dependencies. This tool works independently of the other Decorator packages and VRCIcons.

## Usage

Open **Tools → UnityDecorator → AnimationDecorator → Settings** or select **UnityDecorator → AnimationDecorator** in Preferences.

<details>
<summary><strong>Animator parameters</strong></summary>

The **Parameters** tab shows Float, Int, Bool or Trigger in the unused space before each value control. Labels hide while renaming or when the name needs the space. Names and controls keep their native positions. The labels follow filtered results and do not modify the Animator Controller.

**Animator → Show Parameter Types** is enabled by default in AnimationDecorator preferences. Turn it off to restore the native layout.

</details>

<details>
<summary><strong>Layers and conditions</strong></summary>

Click a layer row first. F2 starts Unity’s rename field. Ctrl+C copies the selected layer, Ctrl+V appends it to the current controller, and Ctrl+D creates a duplicate. On macOS use Command for the clipboard shortcuts. Use F2 without modifiers. Adding Shift or Alt leaves shortcuts to Unity. Switch controllers between copy and paste to transfer a layer. The clipboard refers to the source layer until you paste. Keep it available and do not rename it before pasting.

Layer copies own their state machines, states, transitions, behaviours and blend trees. They share animation clips and avatar masks. Missing parameters referenced by transition conditions, active state controls and blend trees are added with their original defaults. Parameters referenced only from custom scripts are outside this scan. Existing names retain their target values and types. Check the Console for a warning if types differ and review those conditions. Synchronized layers cannot be copied independently. Each paste or duplicate is one undo step.

The Animator + button sets new layer weights to 1 by default. The list reveals new parameters and layers as well as edited layers. Changing a condition parameter keeps its comparison mode if the new type supports it. Each of these actions has a separate preference.

</details>

<details>
<summary><strong>State labels</strong></summary>

Each state shows its name above its motion. The icon identifies a clip or blend tree and a loop icon follows looping clips. Unassigned motions read None. WD (Write Defaults), B (behaviour), S (speed parameter) and M (motion time parameter) are dimmed when inactive. Hold Alt to reveal applicable labels that are turned off in preferences.

</details>

<details>
<summary><strong>Canvas</strong></summary>

The custom grid is enabled by default. Turn off **Canvas → Custom Grid** to use the native Unity grid. In **Canvas**, customize the background, major and minor lines, node text, selection outline and node fills by category. Each major interval is divided into equal snap steps. Dragging snaps to the grid by default. Hold Ctrl to invert the current snapping preference. Press and release Alt + left click on the same node to open the palette. Dragging or adding Shift, Ctrl or Cmd cancels the gesture. Hover over a swatch to preview it, click to apply, or use the reset tile to return to the category color. Use + to add a shared swatch, then click it to apply. Right-click a custom swatch to remove it without changing existing node, folder or object colors.

</details>

<details>
<summary><strong>Preferences and Data</strong></summary>

Display preferences are stored in `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`.

Individual colors are stored in `UserSettings/UnityDecorator/AnimationDecorator.Data.asset`. Undo and Redo affect the node color. Editing shared swatches or choosing a recent color does not add an Undo step. Swatches and the last selected color are shared with HierarchyDecorator and ProjectDecorator in `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. Restoring preferences leaves personal colors, the shared palette and the series language intact. Display options do not write to controller assets.

> **Mixed versions**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0 and AnimationDecorator 1.0.0 record the entire palette in Undo. Undoing one of those older steps can also remove swatches or icons added afterward by an updated tool. For predictable Undo behavior, update all installed tools that share the palette before editing it.

</details>

## UnityDecorator Suite

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md) (`MIT OR Apache-2.0`). See [NOTICE.md](NOTICE.md) for the scope of the grant.

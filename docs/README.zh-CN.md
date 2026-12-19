<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.animationdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <strong>简体中文</strong> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/zh-CN/overview.svg" width="100%" alt="AnimationDecorator · 参数类型与状态标签。 节点配色与网格吸附。"></h1>

<p align="center">
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
  <a href="https://github.com/VRCLearn/AnimationDecorator/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="https://vrclearn.github.io/AnimationDecorator/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 仅限编辑器 &nbsp; · &nbsp; <a href="#installation">安装</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

## 主要功能

### 参数类型

打开 **Parameters**，即可在数值控件旁看到 Float、Int、Bool 或 Trigger。类型标签随搜索结果更新，空间不足时自动隐藏。

<p align="center"><img src="assets/demos/zh-CN/parameters.svg" alt="参数类型"></p>

### 状态标签

直接在状态节点上查看动作名称、剪辑或混合树图标和循环标记。按住 **Alt** 可临时显示隐藏的标签。

<p align="center"><img src="assets/demos/zh-CN/states.svg" alt="状态标签"></p>

### 节点颜色

**按住 Alt 点击节点**打开调色板。悬停预览，点击色块应用，点击重置按钮恢复该类别的颜色。

<p align="center"><img src="assets/demos/zh-CN/colors.svg" alt="节点颜色"></p>

<a id="installation" name="installation"></a>

## 安装

需要 **Unity 2022.3 或更高版本**。每个项目只安装一份，插件仅在编辑器中运行。

<a id="install-via-git" name="install-via-git"></a>

### 通过 Git 安装

在 Package Manager 中选择 **Add package from git URL**，输入下方地址。要固定版本，请在地址末尾加上 `#` 和[发行标签](https://github.com/VRCLearn/AnimationDecorator/releases)。

```text
https://github.com/VRCLearn/AnimationDecorator.git?path=/Packages/com.vrclearn.animationdecorator
```

如果已有本地源码，请选择 **Add package from disk**，然后选择 `Packages/com.vrclearn.animationdecorator/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [添加 VPM 仓库](https://vrclearn.github.io/AnimationDecorator/)，然后在项目中安装 **AnimationDecorator**。VPM 会同时安装 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 或更高版本。

<details>
<summary><strong>手动添加 VPM 仓库</strong></summary>

将以下地址复制到包管理器中。

```text
https://vrclearn.github.io/AnimationDecorator/index.json
```

</details>

<details>
<summary><strong>直接下载 UnityPackage</strong></summary>

从[最新发行版](https://github.com/VRCLearn/AnimationDecorator/releases/latest)下载 `.unitypackage` 并导入 Unity。文件位于 `Assets/VRCLearn/AnimationDecorator`。

</details>

**UPM 和 UnityPackage** 均不会安装 VPM 依赖项。无需安装其他 Decorator 插件或 VRCIcons 也能使用本工具。

<a id="usage" name="usage"></a>

## 使用指南

打开 **Tools → UnityDecorator → AnimationDecorator → Settings**，或在 Preferences 中选择 **UnityDecorator → AnimationDecorator**。

<details>
<summary><strong>Animator 参数</strong></summary>

默认显示参数类型。重命名或参数名过长时标签会自动隐藏，不移动名称和输入控件，也不修改控制器。关闭「Animator → 显示参数类型」可恢复原生布局。

</details>

<details>
<summary><strong>图层与过渡条件</strong></summary>

先点击图层行。**F2** 重命名，**Ctrl+C** 复制，**Ctrl+V** 追加到当前控制器末尾，**Ctrl+D** 创建副本。macOS 使用 Command 代替 Ctrl。F2 单独使用。额外按住 Shift 或 Alt 时由 Unity 处理快捷键。

复制后切换控制器即可跨控制器粘贴。剪贴板保留对源图层的引用，粘贴前请勿删除或重命名源图层。同步图层无法单独复制。每次粘贴或复制副本都可一步撤销。

状态机、状态、过渡、行为和混合树各自独立，动画剪辑和 Avatar Mask 共享。过渡条件、已启用的状态控制项和混合树引用的缺失参数会按原默认值补齐。仅在自定义脚本中引用的参数不在扫描范围内。同名参数保留目标端的类型和值。类型冲突时请查看 Console 警告并核对条件。

用 Animator 的 **+** 按钮新增图层时，权重默认为 1。列表会自动滚动到新增参数以及新增或编辑的图层。更换条件参数时，若新类型支持原比较方式，则保留该方式。这些功能可分别设置。

</details>

<details>
<summary><strong>状态标签</strong></summary>

状态名下方显示动作名，未指定时显示 None。图标区分剪辑和混合树，循环剪辑另有循环标记。WD（Write Defaults）、B（行为）、S（速度参数）、M（动作时间参数）未启用时变暗。按住 Alt 可临时显示设置中隐藏的适用标签。

</details>

<details>
<summary><strong>画布与颜色</strong></summary>

「画布 → 自定义网格」默认开启，关闭后使用 Unity 原生网格。可以设置背景、主次网格线、节点文字、选中轮廓和各类别填充色。主网格间距等分为吸附步长。拖动默认吸附，按住 Ctrl 临时反转当前设置。

只按住 Alt，在同一节点按下并松开鼠标左键。拖动或同时按下 Shift、Ctrl、Cmd 会取消操作。悬停预览，点击应用，重置可恢复类别颜色。点击 **+** 添加共享色块后再点击应用。右键移除自定义色块不会改变已应用的节点、文件夹或对象颜色。

</details>

<details>
<summary><strong>偏好设置与数据</strong></summary>

显示选项保存在 `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`，节点颜色保存在 `UserSettings/UnityDecorator/AnimationDecorator.Data.asset`。显示选项不会写入控制器资源。撤销与重做作用于节点颜色，编辑共享色块或选择最近使用的颜色不会添加撤销记录。通过 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 与 HierarchyDecorator 和 ProjectDecorator 共享色块及上次选择的颜色。还原设置会保留个人颜色、共享调色板和语言。

> **混用不同版本**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0 和 AnimationDecorator 1.0.0 会把整个调色板记入撤销历史。撤销旧版本的操作可能连同新版工具后来添加的色块或图标一起移除。建议先更新所有共享调色板的工具，再编辑调色板。

</details>

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 许可证

可选 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授权范围见 [NOTICE.md](../NOTICE.md)。

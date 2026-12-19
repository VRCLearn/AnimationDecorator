<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.animationdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <strong>繁體中文</strong>
</p>

<h1 align="center"><img src="assets/demos/zh-TW/overview.svg" width="100%" alt="AnimationDecorator · 參數類型與狀態標籤。 節點配色與網格吸附。"></h1>

<p align="center">
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
  <a href="https://github.com/VRCLearn/AnimationDecorator/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="https://vrclearn.github.io/AnimationDecorator/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 僅限編輯器 &nbsp; · &nbsp; <a href="#installation">安裝</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

## 主要功能

### 參數類型

開啟 **Parameters**，即可在數值控制項旁看到 Float、Int、Bool 或 Trigger。類型標籤會隨搜尋結果更新，空間不足時自動隱藏。

<p align="center"><img src="assets/demos/zh-TW/parameters.svg" alt="參數類型"></p>

### 狀態標籤

直接在狀態節點上查看動作名稱、剪輯或混合樹圖示與循環標記。按住 **Alt** 可暫時顯示隱藏的標籤。

<p align="center"><img src="assets/demos/zh-TW/states.svg" alt="狀態標籤"></p>

### 節點顏色

**按住 Alt 點選節點**開啟調色盤。將滑鼠移到色票上預覽，點選套用，按重設按鈕可恢復該類別的顏色。

<p align="center"><img src="assets/demos/zh-TW/colors.svg" alt="節點顏色"></p>

<a id="installation" name="installation"></a>

## 安裝

需要 **Unity 2022.3 或更高版本**。每個專案只安裝一份，外掛程式僅在編輯器中執行。

<a id="install-via-git" name="install-via-git"></a>

### 透過 Git 安裝

在 Package Manager 中選擇 **Add package from git URL**，輸入下方網址。要固定版本，請在網址末尾加上 `#` 和[發行標籤](https://github.com/VRCLearn/AnimationDecorator/releases)。

```text
https://github.com/VRCLearn/AnimationDecorator.git?path=/Packages/com.vrclearn.animationdecorator
```

如果已有本機原始碼，請選擇 **Add package from disk**，然後選擇 `Packages/com.vrclearn.animationdecorator/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [新增 VPM 套件庫](https://vrclearn.github.io/AnimationDecorator/)，然後在專案中安裝 **AnimationDecorator**。VPM 會同時安裝 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 或更高版本。

<details>
<summary><strong>手動新增 VPM 套件庫</strong></summary>

將以下網址貼到套件管理員中。

```text
https://vrclearn.github.io/AnimationDecorator/index.json
```

</details>

<details>
<summary><strong>直接下載 UnityPackage</strong></summary>

從[最新發行版](https://github.com/VRCLearn/AnimationDecorator/releases/latest)下載 `.unitypackage` 並匯入 Unity。檔案位於 `Assets/VRCLearn/AnimationDecorator`。

</details>

**UPM 和 UnityPackage** 均不會安裝 VPM 相依套件。不必安裝其他 Decorator 外掛程式或 VRCIcons 也能使用本工具。

<a id="usage" name="usage"></a>

## 使用指南

開啟 **Tools → UnityDecorator → AnimationDecorator → Settings**，或在 Preferences 中選擇 **UnityDecorator → AnimationDecorator**。

<details>
<summary><strong>Animator 參數</strong></summary>

預設顯示參數類型。重新命名或參數名過長時標籤會自動隱藏，不移動名稱和輸入控制項，也不修改控制器。關閉「Animator → 顯示參數類型」可恢復原生版面配置。

</details>

<details>
<summary><strong>圖層與過渡條件</strong></summary>

先點選圖層列。**F2** 重新命名，**Ctrl+C** 複製，**Ctrl+V** 追加到目前控制器末尾，**Ctrl+D** 建立副本。macOS 使用 Command 代替 Ctrl。F2 單獨使用。額外按住 Shift 或 Alt 時由 Unity 處理快速鍵。

複製後切換控制器即可跨控制器貼上。剪貼簿保留對來源圖層的引用，貼上前請勿刪除或重新命名來源圖層。同步圖層無法單獨複製。每次貼上或複製副本都可一步復原。

狀態機、狀態、過渡、行為和混合樹各自獨立，動畫剪輯和 Avatar Mask 共用。過渡條件、已啟用的狀態控制項和混合樹引用的缺失參數會按原預設值補齊。僅在自訂指令碼中引用的參數不在掃描範圍內。同名參數保留目標端的類型和值。類型衝突時請查看 Console 警告並核對條件。

用 Animator 的 **+** 按鈕新增圖層時，權重預設為 1。清單會自動捲動到新增參數以及新增或編輯的圖層。更換條件參數時，若新類型支援原比較方式，則保留該方式。這些功能可分別設定。

</details>

<details>
<summary><strong>狀態標籤</strong></summary>

狀態名下方顯示動作名，未指定時顯示 None。圖示區分剪輯和混合樹，循環剪輯另有循環標記。WD（Write Defaults）、B（行為）、S（速度參數）、M（動作時間參數）未啟用時變暗。按住 Alt 可臨時顯示設定中隱藏的適用標籤。

</details>

<details>
<summary><strong>畫布與顏色</strong></summary>

「畫布 → 自訂網格」預設開啟，關閉後使用 Unity 原生網格。可以設定背景、主次網格線、節點文字、選取輪廓和各類別填充色。主網格間距等分為吸附步長。拖曳預設吸附，按住 Ctrl 臨時反轉目前設定。

只按住 Alt，在同一節點按下並放開滑鼠左鍵。拖曳或同時按下 Shift、Ctrl、Cmd 會取消操作。停留預覽，點選套用，重設可恢復類別顏色。點選 **+** 新增共用色票後再點選套用。右鍵移除自訂色票不會改變已套用的節點、資料夾或物件顏色。

</details>

<details>
<summary><strong>偏好設定與資料</strong></summary>

顯示選項儲存在 `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`，節點顏色儲存在 `UserSettings/UnityDecorator/AnimationDecorator.Data.asset`。顯示選項不會寫入控制器資產。復原與重做作用於節點顏色，編輯共用色票或選擇最近使用的顏色不會新增復原紀錄。透過 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 與 HierarchyDecorator 和 ProjectDecorator 共用色票及上次選擇的顏色。復原設定會保留個人顏色、共用調色盤和語言。

> **混用不同版本**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0 和 AnimationDecorator 1.0.0 會把整個調色盤記入復原紀錄。復原舊版本的操作可能連同新版工具後來新增的色票或圖示一起移除。建議先更新所有共用調色盤的工具，再編輯調色盤。

</details>

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 授權條款

可選 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授權範圍見 [NOTICE.md](../NOTICE.md)。

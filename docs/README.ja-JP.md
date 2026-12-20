<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.animationdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <strong>日本語</strong> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ja-JP/overview.svg" width="100%" alt="AnimationDecorator · パラメーターの型とステートのラベル。 ノードの色分けとグリッドスナップ。"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/AnimationDecorator/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/AnimationDecorator/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="#installation">インストール</a> &nbsp; · &nbsp; <a href="#usage">使い方</a></p>

## 主な機能

### パラメーターの型

**Parameters** を開くと値の横に Float、Int、Bool、Trigger が表示されます。検索結果に追従し、幅が足りないときは自動で隠れます。

<p align="center"><img src="assets/demos/ja-JP/parameters.svg" alt="パラメーターの型"></p>

### ステートのラベル

モーション名、クリップとブレンドツリーの区別、ループの有無をステート上で確認できます。**Alt** を押している間は非表示のラベルも確認できます。

<p align="center"><img src="assets/demos/ja-JP/states.svg" alt="ステートのラベル"></p>

### ノードの色

**ノードを Alt＋クリック** してパレットを開きます。色にカーソルを合わせて確認し、クリックで適用します。リセットするとカテゴリーの色に戻ります。

<p align="center"><img src="assets/demos/ja-JP/colors.svg" alt="ノードの色"></p>

<a id="installation" name="installation"></a>

## インストール

**Unity 2022.3 以降**が必要です。プロジェクトごとに 1 つだけインストールしてください。エディター内でのみ動作します。

<a id="install-via-git" name="install-via-git"></a>

### Git でインストール

Package Manager で **Add package from git URL** を選び、次の URL を入力します。バージョンを固定するには末尾に `#` と[リリースタグ](https://github.com/VRCLearn/AnimationDecorator/releases)を付けます。

```text
https://github.com/VRCLearn/AnimationDecorator.git?path=/Packages/com.vrclearn.animationdecorator
```

ローカルに取得済みの場合は **Add package from disk** を選び、`Packages/com.vrclearn.animationdecorator/package.json` を指定します。

### VPM & UnityPackage

**VCC または ALCOMD3 をお使いの場合**は、[VPM リポジトリを追加](https://vrclearn.github.io/AnimationDecorator/)し、プロジェクトに **AnimationDecorator** をインストールします。VPM では [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 以降も一緒にインストールされます。

<details>
<summary><strong>VPM リポジトリを手動で追加する</strong></summary>

次の URL をパッケージマネージャーに貼り付けます。

```text
https://vrclearn.github.io/AnimationDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage を直接ダウンロードする</strong></summary>

[最新リリース](https://github.com/VRCLearn/AnimationDecorator/releases/latest)から `.unitypackage` をダウンロードし、Unity にインポートします。ファイルは `Assets/VRCLearn/AnimationDecorator` に配置されます。

</details>

**UPM と UnityPackage** では VPM の依存パッケージはインストールされません。他の Decorator ツールや VRCIcons がなくても単独で使えます。

<a id="usage" name="usage"></a>

## 使い方

**Tools → UnityDecorator → AnimationDecorator → Settings** を開くか、Preferences で **UnityDecorator → AnimationDecorator** を選びます。

<details>
<summary><strong>Animator のパラメーター</strong></summary>

型の表示は既定でオンです。名前の変更中や長い名前で余白がない場合は隠れます。名前と入力欄の位置は変わらず、コントローラーも変更されません。標準の表示に戻すには「Animator → パラメーターの型を表示」をオフにします。

</details>

<details>
<summary><strong>レイヤーと遷移条件</strong></summary>

レイヤーの行を選択して **F2** で名前を変更します。**Ctrl+C** でコピー、**Ctrl+V** で末尾に追加、**Ctrl+D** で複製します。macOS では Ctrl の代わりに Command を使います。F2 は単独で押します。Shift や Alt を加えると Unity 標準の操作になります。

コピー後にコントローラーを切り替えると別のコントローラーに貼り付けられます。貼り付けまでは元のレイヤーを削除したり改名したりしないでください。同期レイヤーは単独ではコピーできません。貼り付けや複製は 1 回の Undo で戻せます。

ステートマシン、ステート、遷移、ビヘイビア、ブレンドツリーは複製され、クリップとアバターマスクは共有されます。遷移条件、有効なステート制御、ブレンドツリーで使う不足パラメーターは元の既定値で追加されます。スクリプトからのみ参照するものは対象外です。同名の既存パラメーターは貼り付け先の型と値を維持します。型が違う場合は Console の警告と条件を確認してください。

Animator の **+** で追加したレイヤーの初期ウェイトは 1 です。新しいパラメーターや追加・編集したレイヤーまで自動スクロールします。条件のパラメーターを変更すると、新しい型で使える比較方法は維持されます。各機能は個別に設定できます。

</details>

<details>
<summary><strong>ステートのラベル</strong></summary>

ステート名の下にモーション名が表示され、未設定なら None になります。クリップとブレンドツリーはアイコンで区別され、ループするクリップにはループ記号が付きます。WD（Write Defaults）、B（ビヘイビア）、S（速度パラメーター）、M（モーション時間パラメーター）は無効なときに薄くなります。Alt を押している間、設定で隠したラベルも表示されます。

</details>

<details>
<summary><strong>キャンバスと色</strong></summary>

「キャンバス → カスタムグリッド」は既定でオンです。オフで標準グリッドに戻ります。背景、主線と補助線、文字、選択枠、カテゴリー別の塗りを調整できます。主線の間隔を等分した単位でスナップします。既定はオンで、ドラッグ中に Ctrl を押すと一時的に反転します。

Alt だけを押し、同じノード上で左ボタンを押して離します。ドラッグや Shift、Ctrl、Cmd の併用でキャンセルされます。色にカーソルを合わせて確認し、クリックで適用します。先頭でカテゴリー色に戻せます。**+** で共有色を追加してから選択します。右クリックで色見本を削除しても適用済みの色は変わりません。

</details>

<details>
<summary><strong>環境設定とデータ</strong></summary>

表示設定は `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`、ノードごとの色は `UserSettings/UnityDecorator/AnimationDecorator.Data.asset` に保存されます。表示設定はコントローラーに書き込まれません。Undo と Redo はノードの色に適用され、色見本や最近使った色の変更は履歴に入りません。HierarchyDecorator と ProjectDecorator とは `UserSettings/UnityDecorator/UnityDecorator.Palette.json` で色見本と最後の色を共有します。設定を復元しても個人の色、共有パレット、言語は保持されます。

> **異なるバージョンを併用する場合**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0、AnimationDecorator 1.0.0 はパレット全体を Undo に記録します。古い操作を取り消すと、更新後に追加した色見本やアイコンまで消える場合があります。編集前にパレットを共有するすべてのツールを更新してください。

</details>

## UnityDecorator ツールセット

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## ライセンス

[MIT](../LICENSE-MIT.md) または [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）を選べます。許諾範囲は [NOTICE.md](../NOTICE.md) をご覧ください。

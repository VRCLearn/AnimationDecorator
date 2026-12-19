<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.animationdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <strong>한국어</strong> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ko-KR/overview.svg" width="100%" alt="AnimationDecorator · 파라미터 타입과 상태 레이블. 노드 색상과 그리드 스냅."></h1>

<p align="center">
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
  <a href="https://github.com/VRCLearn/AnimationDecorator/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="https://vrclearn.github.io/AnimationDecorator/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="#installation">설치</a> &nbsp; · &nbsp; <a href="#usage">사용 안내</a></p>

## 주요 기능

### 파라미터 타입

**Parameters** 탭에서 값 옆에 Float, Int, Bool, Trigger가 표시됩니다. 검색 결과에 따라 표시되며 공간이 부족하면 숨겨집니다.

<p align="center"><img src="assets/demos/ko-KR/parameters.svg" alt="파라미터 타입"></p>

### 상태 레이블

상태에서 모션 이름, 클립과 블렌드 트리 아이콘, 반복 여부를 확인하세요. **Alt** 키를 누르고 있으면 숨겨진 레이블도 보입니다.

<p align="center"><img src="assets/demos/ko-KR/states.svg" alt="상태 레이블"></p>

### 노드 색상

**Alt 키를 누른 채 노드를 클릭**하면 팔레트가 열립니다. 색상에 마우스를 올려 미리 보고 클릭해 적용하세요. 초기화하면 카테고리 색상으로 돌아갑니다.

<p align="center"><img src="assets/demos/ko-KR/colors.svg" alt="노드 색상"></p>

<a id="installation" name="installation"></a>

## 설치

**Unity 2022.3 이상**이 필요합니다. 프로젝트마다 한 번만 설치하세요. 에디터에서만 실행됩니다.

<a id="install-via-git" name="install-via-git"></a>

### Git으로 설치

Package Manager에서 **Add package from git URL**을 선택하고 아래 URL을 입력하세요. 특정 버전을 고정하려면 끝에 `#`과 [릴리스 태그](https://github.com/VRCLearn/AnimationDecorator/releases)를 붙이세요.

```text
https://github.com/VRCLearn/AnimationDecorator.git?path=/Packages/com.vrclearn.animationdecorator
```

로컬에 소스가 있다면 **Add package from disk**를 선택한 다음 `Packages/com.vrclearn.animationdecorator/package.json`을 지정하세요.

### VPM & UnityPackage

**VCC 또는 ALCOMD3를 사용하시나요?** [VPM 저장소를 추가](https://vrclearn.github.io/AnimationDecorator/)한 다음 프로젝트에 **AnimationDecorator**를 설치하세요. VPM이 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 이상도 함께 설치합니다.

<details>
<summary><strong>VPM 저장소 직접 추가</strong></summary>

다음 URL을 패키지 관리자에 붙여 넣으세요.

```text
https://vrclearn.github.io/AnimationDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage 직접 다운로드</strong></summary>

[최신 릴리스](https://github.com/VRCLearn/AnimationDecorator/releases/latest)에서 `.unitypackage`를 내려받아 Unity로 임포트하세요. 파일은 `Assets/VRCLearn/AnimationDecorator`에 설치됩니다.

</details>

**UPM과 UnityPackage**는 VPM 종속 패키지를 설치하지 않습니다. 다른 Decorator 패키지나 VRCIcons 없이도 사용할 수 있습니다.

<a id="usage" name="usage"></a>

## 사용 안내

**Tools → UnityDecorator → AnimationDecorator → Settings**를 열거나 Preferences에서 **UnityDecorator → AnimationDecorator**를 선택하세요.

<details>
<summary><strong>Animator 파라미터</strong></summary>

타입 표시는 기본으로 켜져 있습니다. 이름을 바꾸거나 긴 이름으로 여백이 부족하면 숨겨집니다. 이름과 입력란의 위치는 그대로이며 컨트롤러는 수정되지 않습니다. 기본 화면으로 돌아가려면 ‘Animator → 파라미터 타입 표시’를 끄세요.

</details>

<details>
<summary><strong>레이어와 전환 조건</strong></summary>

레이어 행을 선택하고 **F2**로 이름을 바꾸세요. **Ctrl+C**로 복사하고 **Ctrl+V**로 끝에 추가하거나 **Ctrl+D**로 복제합니다. macOS에서는 Ctrl 대신 Command를 사용합니다. F2는 단독으로 누르세요. Shift나 Alt를 함께 누르면 Unity 기본 동작이 적용됩니다.

복사 후 다른 컨트롤러로 전환해 붙여넣을 수 있습니다. 붙여넣을 때까지 원본 레이어를 삭제하거나 이름을 바꾸지 마세요. 동기화된 레이어는 단독 복사가 불가능합니다. 붙여넣기와 복제는 각각 한 번에 실행 취소할 수 있습니다.

상태 머신, 상태, 전환, 동작, 블렌드 트리는 복제되고 클립과 아바타 마스크는 공유됩니다. 전환 조건, 활성화된 상태 제어, 블렌드 트리에서 참조하는 누락된 파라미터는 원래 기본값으로 추가됩니다. 스크립트에서만 참조하는 항목은 제외됩니다. 이름이 같으면 대상의 타입과 값을 유지합니다. 타입이 다르면 콘솔 경고와 해당 조건을 확인하세요.

Animator의 **+** 버튼으로 추가한 레이어의 기본 가중치는 1입니다. 새 파라미터나 추가·편집한 레이어가 보이도록 스크롤합니다. 조건의 파라미터를 변경해도 새 타입에서 지원하는 비교 방식은 유지합니다. 각 기능은 따로 설정할 수 있습니다.

</details>

<details>
<summary><strong>상태 레이블</strong></summary>

상태 이름 아래에 모션 이름이 표시되며 미할당 시 None으로 표시됩니다. 아이콘으로 클립과 블렌드 트리를 구분하고 반복 클립에는 반복 표시가 붙습니다. WD(Write Defaults), B(동작), S(속도 파라미터), M(모션 시간 파라미터)은 비활성 상태에서 흐려집니다. Alt를 누르면 설정에서 숨긴 레이블도 잠시 표시됩니다.

</details>

<details>
<summary><strong>캔버스와 색상</strong></summary>

‘캔버스 → 사용자 지정 그리드’는 기본으로 켜져 있습니다. 끄면 Unity 기본 그리드로 돌아갑니다. 배경, 주선과 보조선, 텍스트, 선택 테두리, 카테고리별 채우기를 조절할 수 있습니다. 주선 간격을 균등 분할한 단위로 스냅합니다. 기본으로 켜져 있으며 드래그 중 Ctrl을 누르면 일시적으로 반전됩니다.

Alt만 누른 채 같은 노드에서 마우스 왼쪽 버튼을 눌렀다 놓으세요. 드래그하거나 Shift, Ctrl, Cmd를 함께 누르면 취소됩니다. 마우스를 올려 미리 보고 클릭해 적용하세요. 초기화하면 카테고리 색상으로 돌아갑니다. **+** 버튼으로 공유 색상을 추가한 뒤 클릭해 적용합니다. 사용자 견본을 우클릭해 삭제해도 적용된 색상은 유지됩니다.

</details>

<details>
<summary><strong>환경 설정과 데이터</strong></summary>

표시 설정은 `UserSettings/UnityDecorator/AnimationDecorator.Settings.asset`, 개별 노드 색상은 `UserSettings/UnityDecorator/AnimationDecorator.Data.asset` 파일에 저장됩니다. 표시 설정은 컨트롤러를 수정하지 않습니다. 실행 취소와 다시 실행은 노드 색상에 적용됩니다. 견본 편집과 최근 색상 선택은 기록되지 않습니다. `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 파일에서 HierarchyDecorator 및 ProjectDecorator와 견본과 마지막 색상을 공유합니다. 초기화해도 개인 색상, 공유 팔레트, 언어는 유지됩니다.

> **여러 버전을 함께 사용하는 경우**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0, AnimationDecorator 1.0.0은 팔레트 전체를 실행 취소 기록에 저장합니다. 이전 작업을 취소하면 업데이트 후 추가한 견본이나 아이콘도 삭제될 수 있습니다. 편집 전에 팔레트를 공유하는 모든 도구를 업데이트하세요.

</details>

## UnityDecorator 도구 모음

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 라이선스

[MIT](../LICENSE-MIT.md) 또는 [Apache-2.0](../LICENSE-APACHE.md) 중 선택하세요(`MIT OR Apache-2.0`). 허용 범위는 [NOTICE.md](../NOTICE.md)를 참조하세요.

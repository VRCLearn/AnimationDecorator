// Copyright (c) 2026 VRCLearn.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.AnimationDecorator.Editor
{
    internal enum SettingsLanguage
    {
        Auto,
        English,
        Japanese,
        Korean,
        TraditionalChinese,
        SimplifiedChinese
    }

    [InitializeOnLoad]
    internal static class SettingsLocalization
    {
        private const string PreferenceKey = "com.vrclearn.unitydecorator.language";
        private const string LanguageListeners = PreferenceKey + ".listeners";
        private static readonly string[] LanguageCodes = { "auto", "en-US", "ja-JP", "ko-KR", "zh-TW", "zh-CN" };
        internal static readonly string[] LanguageNames = { "Auto", "English", "日本語", "한국어", "繁體中文", "简体中文" };

        private static readonly Dictionary<string, string[]> Translations = new Dictionary<string, string[]>
        {
            { "Alt + Click", new[] { "Alt + クリック", "Alt + 클릭", "Alt + 按一下", "Alt + 单击" } },
            { "Restore the default settings for {0}? Your data, language and other tools’ settings will be kept.", new[] { "{0} の設定を既定に戻しますか？データ、言語、他のツールの設定は保持されます。", "{0} 설정을 기본값으로 복원할까요? 데이터, 언어 및 다른 도구의 설정은 유지됩니다.", "要恢復 {0} 的預設設定嗎？將保留個人資料、語言和其他工具的設定。", "要恢复 {0} 的默认设置吗？将保留个人数据、语言和其他工具的设置。" } },
            { "Language", new[] { "言語", "언어", "語言", "语言" } },
            { "Restore Defaults", new[] { "既定に戻す", "기본값 복원", "恢復預設", "恢复默认" } },
            { "No settings to reset", new[] { "リセットできる設定はありません", "초기화할 설정이 없습니다", "沒有可重設的設定", "暂无可重置的设置" } },
            { "Restore Default Settings", new[] { "既定の設定に戻す", "기본 설정 복원", "恢復預設設定", "恢复默认设置" } },
            { "Restore", new[] { "元に戻す", "복원", "恢復", "恢复" } },
            { "GitHub Repository", new[] { "GitHub リポジトリ", "GitHub 저장소", "GitHub 儲存庫", "GitHub 仓库" } },
            { "VRCLearn on GitHub", new[] { "GitHub の VRCLearn", "GitHub의 VRCLearn", "VRCLearn 的 GitHub 組織", "VRCLearn 的 GitHub 组织" } },
            { "Cancel", new[] { "キャンセル", "취소", "取消", "取消" } },
            { "Check for Updates", new[] { "更新を確認", "업데이트 확인", "檢查更新", "检查更新" } },
            { "Checking…", new[] { "確認中…", "확인 중…", "檢查中…", "检查中…" } },
            { "Open Release", new[] { "リリースを開く", "릴리스 열기", "開啟發行頁", "打开发布页" } },
            { "No public release", new[] { "公開版なし", "공개 버전 없음", "無公開版本", "无公开版本" } },
            { "Access limited", new[] { "アクセス制限", "접근 제한", "存取受限", "访问受限" } },
            { "Check failed", new[] { "確認失敗", "확인 실패", "檢查失敗", "检查失败" } },
            { "Unknown version", new[] { "バージョン不明", "버전 알 수 없음", "版本未知", "版本未知" } },
            { "Local is newer", new[] { "ローカル版が新しい", "로컬 버전이 최신", "本機版本較新", "本地版本较新" } },
            { "Up to date", new[] { "最新版です", "최신 버전", "已是最新版", "已是最新版" } },
            { "Installed Tools", new[] { "インストール済みツール", "설치된 도구", "已安裝的工具", "已安装的工具" } },
            { "State Labels", new[] { "ステート表示", "상태 표시", "狀態標記", "状态标识" } },
            { "Canvas", new[] { "キャンバス", "캔버스", "畫布", "画布" } },
            { "Parameters", new[] { "パラメーター", "파라미터", "參數", "参数" } },
            { "Scroll to New Parameters", new[] { "新しいパラメーターまでスクロール", "새 파라미터로 스크롤", "捲動至新增參數", "滚动到新增参数" } },
            { "Keep Compatible Condition Modes", new[] { "互換性のある比較方法を維持", "호환되는 조건 모드 유지", "保留相容的條件模式", "保留兼容的条件模式" } },
            { "Layers", new[] { "レイヤー", "레이어", "圖層", "图层" } },
            { "Rename Layer", new[] { "レイヤー名を変更", "레이어 이름 변경", "重新命名圖層", "重命名图层" } },
            { "Reveal Added or Edited Layers", new[] { "追加・編集したレイヤーを表示", "추가하거나 편집한 레이어 표시", "捲動至新增或編輯的圖層", "滚动到新增或编辑的图层" } },
            { "Set New Layer Weight to 1", new[] { "新規レイヤーのウェイトを1にする", "새 레이어 가중치를 1로 설정", "新圖層權重設為 1", "新建图层权重设为 1" } },
            { "Copy, Paste and Duplicate Layers", new[] { "レイヤーのコピー・貼り付け・複製", "레이어 복사, 붙여넣기 및 복제", "複製、貼上與建立圖層副本", "复制、粘贴和创建图层副本" } },
            { "Motion Name", new[] { "モーション名", "모션 이름", "動作名稱", "动画名称" } },
            { "State Behaviours", new[] { "ステートのビヘイビア", "상태 동작", "狀態行為", "状态行为" } },
            { "Write Defaults", new[] { "デフォルト値を書き込む", "기본값 쓰기", "寫入預設值", "写入默认值" } },
            { "Motion Time Parameter", new[] { "モーション時間パラメーター", "모션 시간 파라미터", "動作時間參數", "动画时间参数" } },
            { "Speed Parameter", new[] { "速度パラメーター", "속도 파라미터", "速度參數", "速度参数" } },
            { "Blend Tree Icon", new[] { "ブレンドツリーのアイコン", "블렌드 트리 아이콘", "混合樹圖示", "混合树图标" } },
            { "Loop Time Icon", new[] { "ループアイコン", "루프 아이콘", "循環圖示", "循环图标" } },
            { "Hold to Reveal All Labels", new[] { "長押しですべての表示を有効化", "누르는 동안 모든 표시 보기", "按住顯示全部標記", "按住显示全部标识" } },
            { "Grid", new[] { "グリッド", "그리드", "網格", "网格" } },
            { "Snap to Grid", new[] { "グリッドにスナップ", "그리드에 맞추기", "吸附到網格", "网格吸附" } },
            { "Hold Ctrl while dragging to invert snapping.", new[] { "ドラッグ中に Ctrl を押すとスナップが反転します。", "드래그 중 Ctrl을 누르면 스냅이 반대로 작동합니다.", "拖曳時按住 Ctrl 暫時反轉吸附狀態。", "拖动时按住 Ctrl 临时反转吸附状态。" } },
            { "Custom Grid", new[] { "カスタムグリッド", "사용자 지정 그리드", "自訂網格", "自定义网格" } },
            { "Major Grid Size", new[] { "主グリッドの間隔", "주 그리드 간격", "主網格大小", "主网格大小" } },
            { "Subdivisions", new[] { "分割数", "세분화 수", "次網格細分數", "次网格细分数" } },
            { "Major Lines", new[] { "主グリッド線", "주 그리드 선", "主網格線", "主网格线" } },
            { "Minor Lines", new[] { "補助グリッド線", "보조 그리드 선", "次網格線", "次网格线" } },
            { "Custom Text Color", new[] { "テキスト色を変更", "텍스트 색상 지정", "自訂文字顏色", "自定义文字颜色" } },
            { "Node Text", new[] { "ノード文字", "노드 텍스트", "節點文字", "节点文字" } },
            { "Custom Selection Color", new[] { "選択色を変更", "선택 색상 지정", "自訂選取顏色", "自定义选中颜色" } },
            { "Selection Outline", new[] { "選択枠", "선택 테두리", "選取外框", "选中边框" } },
            { "None", new[] { "なし", "없음", "空", "空" } },
            { "Custom Background", new[] { "背景色を変更", "배경색 사용자 지정", "自訂背景色", "自定义背景色" } },
            { "Background", new[] { "背景", "배경", "背景", "背景" } },
            { "Node Colors", new[] { "ノードの色", "노드 색상", "節點顏色", "节点颜色" } },
            { "Individual Node Colors", new[] { "ノードごとに色を設定", "개별 노드 색상", "個別節點上色", "单独为节点上色" } },
            { "Color by Node Type", new[] { "種類別に色を設定", "노드 유형별 색상", "依節點類型上色", "按节点类型上色" } },
            { "State", new[] { "ステート", "상태", "一般狀態", "普通状态" } },
            { "Default State", new[] { "デフォルトステート", "기본 상태", "預設狀態", "默认状态" } },
            { "Sub-State Machine", new[] { "サブステートマシン", "하위 상태 머신", "子狀態機", "子状态机" } },
            { "Add Color…", new[] { "色を追加…", "색 추가…", "新增色彩…", "添加颜色…" } },
            { "Remove from Palette", new[] { "パレットから削除", "팔레트에서 제거", "從面板移除", "从面板移除" } },
            { "Remove", new[] { "削除", "제거", "移除", "移除" } },
            { "Remove this swatch from the shared palette? Existing colors will be kept.", new[] { "共有パレットからこの色を削除しますか？適用済みの色は保持されます。", "공유 팔레트에서 이 색상을 제거할까요? 적용된 색상은 유지됩니다.", "要從共用調色盤移除此色塊嗎？已套用的顏色會保留。", "要从共享调色板移除此色块吗？已应用的颜色会保留。" } },
            { "Node Color", new[] { "ノードの色", "노드 색상", "節點顏色", "节点颜色" } },
            { "Clear Node Color", new[] { "ノードの色を解除", "노드 색상 지우기", "清除節點顏色", "清除节点颜色" } },
            { "Paste Layer", new[] { "レイヤーを貼り付け", "레이어 붙여넣기", "貼上圖層", "粘贴图层" } },
            { "Copy a layer first.", new[] { "先にレイヤーをコピーしてください。", "먼저 레이어를 복사하세요.", "請先複製圖層。", "请先复制图层。" } },
            { "Copy the layer again.", new[] { "レイヤーを再度コピーしてください。", "레이어를 다시 복사하세요.", "請重新複製圖層。", "请重新复制图层。" } },
            { "The target controller is read-only.", new[] { "対象のコントローラーは読み取り専用です。", "대상 컨트롤러가 읽기 전용입니다.", "目標控制器為唯讀。", "目标控制器为只读。" } },
            { "Synchronized layers require their source layer.", new[] { "同期レイヤーには同期元が必要です。", "동기화된 레이어에는 원본이 필요합니다.", "同步圖層需有來源圖層。", "同步图层需要源图层。" } },
            { "Missing state behaviour.", new[] { "ステートのビヘイビアが見つかりません。", "상태 동작이 누락되었습니다.", "缺少狀態行為指令碼。", "缺少状态行为脚本。" } },
            { "Kept target parameters with different types", new[] { "型が異なるため対象側のパラメーターを維持", "유형이 다른 대상 파라미터 유지", "已保留類型不同的目標參數", "已保留类型不同的目标参数" } },
            { "Show Parameter Types", new[] { "パラメーターの型を表示", "파라미터 타입 표시", "顯示參數類型", "显示参数类型" } },
        };

        private static SettingsLanguage language = SettingsLanguage.Auto;
        private static SettingsLanguage automaticLanguage = SettingsLanguage.English;

        static SettingsLocalization()
        {
            // DockArea can deserialize GUIContent owners before Unity permits native
            // preference and system-language queries. Static lookups stay managed-only.
            EditorApplication.update += InitializeLanguage;
        }

        private static void InitializeLanguage()
        {
            EditorApplication.update -= InitializeLanguage;
            automaticLanguage = AutomaticLanguage();
            // Share changes inside this editor without requiring another Decorator assembly.
            var domain = AppDomain.CurrentDomain;
            var listeners = domain.GetData(LanguageListeners) as Action;
            domain.SetData(LanguageListeners, listeners + ApplyLanguage);
            ApplyLanguage();
        }

        private static void ApplyLanguage()
        {
            language = LoadLanguage();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        }

        private static SettingsLanguage LoadLanguage()
        {
            int index = Array.IndexOf(LanguageCodes, EditorPrefs.GetString(PreferenceKey, "auto"));
            return index < 0 ? SettingsLanguage.English : (SettingsLanguage)index;
        }

        private static SettingsLanguage AutomaticLanguage()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Japanese:
                    return SettingsLanguage.Japanese;
                case SystemLanguage.Korean:
                    return SettingsLanguage.Korean;
                case SystemLanguage.ChineseTraditional:
                    return SettingsLanguage.TraditionalChinese;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified:
                    return SettingsLanguage.SimplifiedChinese;
                default:
                    return SettingsLanguage.English;
            }
        }

        internal static SettingsLanguage Language
        {
            get => language;
            set
            {
                if ((int)value < 0 || (int)value >= LanguageCodes.Length || language == value)
                    return;

                EditorPrefs.SetString(PreferenceKey, LanguageCodes[(int)value]);
                (AppDomain.CurrentDomain.GetData(LanguageListeners) as Action)?.Invoke();
            }
        }

        internal static string Text(string source)
        {
            SettingsLanguage resolvedLanguage = language == SettingsLanguage.Auto ? automaticLanguage : language;
            if (string.IsNullOrEmpty(source) || resolvedLanguage == SettingsLanguage.English)
                return source;

            return Translations.TryGetValue(source, out string[] translations) ? translations[(int)resolvedLanguage - (int)SettingsLanguage.Japanese] : source;
        }
    }
}

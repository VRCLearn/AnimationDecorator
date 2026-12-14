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
            { "Language", new[] { "言語", "언어", "語言", "语言" } },
            { "Installed Tools", new[] { "インストール済みツール", "설치된 도구", "已安裝的工具", "已安装的工具" } },
            { "This version contains no animation tools.", new[] { "このバージョンにはアニメーションツールが含まれていません。", "이 버전에는 애니메이션 도구가 포함되어 있지 않습니다.", "此版本尚未提供動畫工具。", "此版本暂未提供动画工具。" } },
            { "UnityDecorator Home", new[] { "UnityDecorator ホーム", "UnityDecorator 홈", "UnityDecorator 首頁", "UnityDecorator 首页" } },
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

// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UIElements;
using ReorderableList = UnityEditorInternal.ReorderableList;
using static VRCLearn.AnimationDecorator.Editor.SettingsLocalization;

namespace VRCLearn.AnimationDecorator.Editor
{
    internal static class AnimationDecoratorPreferences
    {
        private const string Name = "AnimationDecorator";
        private const string Root = "Tools/UnityDecorator/" + Name + "/";
        // Unity can take the parent priority from any child. Keep three consecutive
        // slots per tool in a high range so independently installed tools stay ordered.
        private const int Order = 100000;
        private const string Path = "UnityDecorator/" + Name;
        private static readonly DecoratorPanel Panel = new DecoratorPanel(Name, UnityDecoratorHome.Animation,
            "Animator", "State Labels", "Canvas");

        [MenuItem(Root + "Settings", false, Order)]
        private static void Open() => SettingsService.OpenUserPreferences(Path);

        [SettingsProvider]
        private static SettingsProvider Provider() => new SettingsProvider(Path, SettingsScope.User)
        {
            keywords = new[] { Name, "UnityDecorator", "Animator", "Parameters", "Layers", "Grid", Text("Show Parameter Types") },
            guiHandler = _ => Draw()
        };

        private static void Draw()
        {
            var s = AnimationOptions.instance;
            int page = Panel.Begin(Restore);
            switch (Event.current.type)
            {
                case EventType.MouseDown:
                case EventType.MouseDrag:
                case EventType.MouseUp:
                case EventType.KeyDown:
                case EventType.ExecuteCommand:
                case EventType.DragPerform:
                    Undo.RecordObject(s, Name);
                    break;
            }
            EditorGUI.BeginChangeCheck();
            switch (page)
            {
                case 0:
                    Panel.Section("Parameters");
                    Panel.Toggle("Show Parameter Types", ref s.showParameterTypes);
                    Panel.Toggle("Scroll to New Parameters", ref s.revealParameters);
                    Panel.Toggle("Keep Compatible Condition Modes", ref s.keepConditionMode);
                    Panel.Section("Layers");
                    Panel.Toggle("Rename Layer", ref s.renameLayer, "F2");
                    Panel.Toggle("Reveal Added or Edited Layers", ref s.revealLayers);
                    Panel.Toggle("Set New Layer Weight to 1", ref s.fullWeight);
                    Panel.Toggle("Copy, Paste and Duplicate Layers", ref s.layerClipboard, Application.platform == RuntimePlatform.OSXEditor ? "Cmd + C / V / D" : "Ctrl + C / V / D");
                    break;
                case 1:
                    Panel.Section("State Labels");
                    Panel.Toggle("Motion Name", ref s.showMotion);
                    Panel.Toggle("State Behaviours", ref s.showBehaviours, marker: "B");
                    Panel.Toggle("Write Defaults", ref s.showWD, marker: "WD");
                    Panel.Toggle("Motion Time Parameter", ref s.showTime, marker: "M");
                    Panel.Toggle("Speed Parameter", ref s.showSpeed, marker: "S");
                    Panel.Toggle("Blend Tree Icon", ref s.showTree);
                    Panel.Toggle("Loop Time Icon", ref s.showLoop);
                    Panel.Toggle("Hold to Reveal All Labels", ref s.altReveal, "Alt");
                    break;
                case 2:
                    Panel.Section("Grid");
                    Panel.Toggle("Snap to Grid", ref s.snap);
                    Panel.Tip("Hold Ctrl while dragging to invert snapping.");
                    Panel.Toggle("Custom Grid", ref s.customGrid);
                    using (new EditorGUI.DisabledScope(!s.customGrid))
                    {
                        s.majorGridSize = Mathf.Clamp(EditorGUI.DelayedIntField(Panel.Input("Major Grid Size"), s.majorGridSize), 10, 1000);
                        s.minorDivisions = Mathf.Clamp(EditorGUI.DelayedIntField(Panel.Input("Subdivisions"), s.minorDivisions), 1, 50);
                        Tint("Major Lines", ref s.majorLine);
                        Tint("Minor Lines", ref s.minorLine);
                    }
                    Panel.Toggle("Custom Background", ref s.customBackground);
                    using (new EditorGUI.DisabledScope(!s.customBackground))
                        Tint("Background", ref s.background);
                    Panel.Section("Node Colors");
                    Panel.Toggle("Custom Text Color", ref s.customText);
                    using (new EditorGUI.DisabledScope(!s.customText))
                        Tint("Node Text", ref s.nodeText);
                    Panel.Toggle("Custom Selection Color", ref s.customHighlight);
                    using (new EditorGUI.DisabledScope(!s.customHighlight))
                        Tint("Selection Outline", ref s.highlight);
                    Panel.Toggle("Individual Node Colors", ref s.individual, Text("Alt + Click"));
                    Panel.Toggle("Color by Node Type", ref s.customColors);
                    using (new EditorGUI.DisabledScope(!s.customColors))
                    {
                        Tint("State", ref s.normal);
                        Tint("Default State", ref s.initial);
                        Tint("Sub-State Machine", ref s.subMachine);
                        Tint("Entry", ref s.entry);
                        Tint("Exit", ref s.exit);
                        Tint("Any State", ref s.any);
                    }
                    break;
            }
            if (EditorGUI.EndChangeCheck()) s.Persist();
        }

        private static void Tint(string label, ref Color color) =>
            color = EditorGUI.ColorField(Panel.Input(label), GUIContent.none, color, true, false, false);

        [MenuItem(Root + "Restore Default Settings…", false, Order + 2)]
        private static void Restore()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"),
                    string.Format(Text("Restore the default settings for {0}? Your data, language and other tools’ settings will be kept."), Name),
                    Text("Restore"), Text("Cancel"))) AnimationOptions.instance.Restore();
        }

        private const string Locale = Root + "Language/";
        [MenuItem(Locale + "Auto", false, Order + 1)]
        private static void Auto() => Language = SettingsLanguage.Auto;
        [MenuItem(Locale + "English", false, Order + 1)]
        private static void English() => Language = SettingsLanguage.English;
        [MenuItem(Locale + "日本語", false, Order + 1)]
        private static void Japanese() => Language = SettingsLanguage.Japanese;
        [MenuItem(Locale + "한국어", false, Order + 1)]
        private static void Korean() => Language = SettingsLanguage.Korean;
        [MenuItem(Locale + "繁體中文", false, Order + 1)]
        private static void Traditional() => Language = SettingsLanguage.TraditionalChinese;
        [MenuItem(Locale + "简体中文", false, Order + 1)]
        private static void Simplified() => Language = SettingsLanguage.SimplifiedChinese;

        [MenuItem(Locale + "Auto", true)]
        [MenuItem(Locale + "English", true)]
        [MenuItem(Locale + "日本語", true)]
        [MenuItem(Locale + "한국어", true)]
        [MenuItem(Locale + "繁體中文", true)]
        [MenuItem(Locale + "简体中文", true)]
        private static bool CheckLanguage()
        {
            for (int i = 0; i < LanguageNames.Length; ++i)
                Menu.SetChecked(Locale + LanguageNames[i], i == (int)Language);
            return true;
        }
    }
}

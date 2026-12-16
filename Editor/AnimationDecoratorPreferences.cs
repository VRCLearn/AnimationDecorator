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
        private const string Path = "UnityDecorator/" + Name;
        private static readonly DecoratorPanel Panel = new DecoratorPanel(Name, UnityDecoratorHome.Animation,
            "Animator", "State Labels", "Canvas");
        private static Vector2 scroll;

        [MenuItem("Tools/UnityDecorator/AnimationDecorator/Settings", false, 10)]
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
            scroll = EditorGUILayout.BeginScrollView(scroll);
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
                    Panel.Toggle("Copy, Paste and Duplicate Layers", ref s.layerClipboard, "Ctrl + C / V / D");
                    break;
                case 1:
                    Panel.Section("State Labels");
                    Panel.Toggle("Motion Name", ref s.showMotion);
                    Panel.Toggle("State Behaviours", ref s.showBehaviours, "B");
                    Panel.Toggle("Write Defaults", ref s.showWD, "WD");
                    Panel.Toggle("Motion Time Parameter", ref s.showTime, "M");
                    Panel.Toggle("Speed Parameter", ref s.showSpeed, "S");
                    Panel.Toggle("Blend Tree Icon", ref s.showTree);
                    Panel.Toggle("Loop Time Icon", ref s.showLoop);
                    Panel.Toggle("Hold to Reveal All Labels", ref s.altReveal, "Alt");
                    break;
                case 2:
                    Panel.Section("Grid");
                    Panel.Toggle("Snap to Grid", ref s.snap);
                    Panel.Tip("Hold Ctrl while dragging to invert snapping.");
                    Panel.Toggle("Custom Grid", ref s.customGrid);
                    if (s.customGrid)
                    {
                        s.majorGridSize = Mathf.Clamp(EditorGUI.DelayedIntField(Panel.Input("Major Grid Size"), s.majorGridSize), 10, 1000);
                        s.minorDivisions = Mathf.Clamp(EditorGUI.DelayedIntField(Panel.Input("Subdivisions"), s.minorDivisions), 1, 50);
                        Tint("Major Lines", ref s.majorLine);
                        Tint("Minor Lines", ref s.minorLine);
                    }
                    Panel.Toggle("Custom Background", ref s.customBackground);
                    if (s.customBackground) Tint("Background", ref s.background);
                    Panel.Section("Node Colors");
                    Panel.Toggle("Custom Text Color", ref s.customText);
                    if (s.customText) Tint("Node Text", ref s.nodeText);
                    Panel.Toggle("Custom Selection Color", ref s.customHighlight);
                    if (s.customHighlight) Tint("Selection Outline", ref s.highlight);
                    Panel.Toggle("Individual Node Colors", ref s.individual, "Alt + Click");
                    Panel.Toggle("Color by Node Type", ref s.customColors);
                    if (s.customColors)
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
            GUILayout.Space(6);
            if (GUI.Button(UnityDecoratorHome.Row(21), Text("UnityDecorator Home"), EditorStyles.miniButton))
            {
                SettingsService.OpenUserPreferences("UnityDecorator");
                GUIUtility.ExitGUI();
            }
            EditorGUILayout.EndScrollView();
        }

        private static void Tint(string label, ref Color color) =>
            color = EditorGUI.ColorField(Panel.Input(label), GUIContent.none, color, true, false, false);

        private static void Restore()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"), Text("Reset AnimationDecorator preferences?"),
                    Text("Restore"), Text("Cancel"))) AnimationOptions.instance.Restore();
        }
    }
}

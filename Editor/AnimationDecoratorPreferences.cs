// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEngine;

namespace VRCLearn.AnimationDecorator.Editor
{
    internal static class AnimationDecoratorPreferences
    {
        private const string Path = "UnityDecorator/AnimationDecorator";

        [MenuItem("Tools/UnityDecorator/AnimationDecorator/Settings", false, 10)]
        private static void Open() => SettingsService.OpenUserPreferences(Path);

        [SettingsProvider]
        private static SettingsProvider Provider() => new SettingsProvider(Path, SettingsScope.User)
        {
            keywords = new[] { "UnityDecorator", "AnimationDecorator" },
            guiHandler = _ => Draw()
        };

        private static void Draw()
        {
            UnityDecoratorHome.PackageHeader("AnimationDecorator", UnityDecoratorHome.Animation, null, "https://github.com/VRCLearn");
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(10);
                GUILayout.Label(SettingsLocalization.Text("This version contains no animation tools."), EditorStyles.wordWrappedMiniLabel);
                GUILayout.Space(10);
            }
            GUILayout.Space(6);
            if (GUI.Button(UnityDecoratorHome.Row(21), SettingsLocalization.Text("UnityDecorator Home"), EditorStyles.miniButton))
            {
                SettingsService.OpenUserPreferences("UnityDecorator");
                GUIUtility.ExitGUI();
            }
        }
    }
}

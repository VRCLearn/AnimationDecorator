// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using ReorderableList = UnityEditorInternal.ReorderableList;
using UnityEngine;

namespace VRCLearn.AnimationDecorator.Editor
{
    [InitializeOnLoad]
    internal static class AnimatorParameterTypes
    {
        private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        private static readonly Type Tool = Type.GetType("UnityEditor.Graphs.AnimatorControllerTool, UnityEditor.Graphs");
        private static readonly FieldInfo View = Tool?.GetField("m_ParameterEditor", Fields);
        private static readonly FieldInfo ListField = View?.FieldType.GetField("m_ParameterList", Fields);
        private static readonly FieldInfo Parameter = View?.FieldType.GetNestedType("Element",
            BindingFlags.Public | BindingFlags.NonPublic)?.GetField("m_Parameter", Fields);
        private static readonly List<Binding> Windows = new List<Binding>();
        private static readonly FieldInfo Rename = View?.FieldType.GetField("m_RenameOverlay", Fields);
        private static readonly MethodInfo IsRenaming = Rename?.FieldType.GetMethod("IsRenaming", Fields);
        private static readonly PropertyInfo RenameIndex = Rename?.FieldType.GetProperty("userData", Fields);
        private const BindingFlags Constants = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        private static readonly FieldInfo ValueWidth = Parameter?.DeclaringType.GetField("kParameterValueWidth", Constants);
        private static readonly FieldInfo Spacing = Parameter?.DeclaringType.GetField("kSpacing", Constants);
        private static readonly float ReservedWidth;
        private static double next;

        static AnimatorParameterTypes()
        {
            if (Application.isBatchMode || ListField == null || Parameter == null) return;
            if (IsRenaming == null || RenameIndex == null || ValueWidth?.IsLiteral != true || Spacing?.IsLiteral != true) return;
            ReservedWidth = Convert.ToSingle(ValueWidth.GetRawConstantValue()) + 2f * Convert.ToSingle(Spacing.GetRawConstantValue());
            EditorApplication.update += Update;
            AssemblyReloadEvents.beforeAssemblyReload += Clear;
            EditorApplication.quitting += Clear;
        }

        internal static void Refresh()
        {
            Clear();
            next = 0;
        }

        private static void Clear()
        {
            foreach (var binding in Windows) binding.Release();
            Windows.Clear();
        }

        private static void Update()
        {
            double now = EditorApplication.timeSinceStartup;
            if (now < next || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            next = now + 0.3;
            if (!AnimationOptions.instance.showParameterTypes) return;

            for (int i = Windows.Count - 1; i >= 0; i--)
            {
                if (Windows[i].Current) continue;
                Windows[i].Release();
                Windows.RemoveAt(i);
            }
            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll(Tool))
            {
                var view = View.GetValue(window);
                if (view == null || !(ListField.GetValue(view) is ReorderableList list)) continue;
                // Only wrap Unity's own renderer. Another extension may already own this list.
                if (list.drawElementCallback?.Target == view)
                    Windows.Add(new Binding(window, list));
            }
        }

        private sealed class Binding
        {
            private readonly EditorWindow window;
            private readonly ReorderableList list;
            private readonly ReorderableList.ElementCallbackDelegate original;
            private readonly ReorderableList.ElementCallbackDelegate draw;
            private readonly GUIContent badge = new GUIContent();
            private GUIStyle label;

            private static string TypeName(AnimatorControllerParameterType type)
            {
                switch (type)
                {
                    case AnimatorControllerParameterType.Float: return "Float";
                    case AnimatorControllerParameterType.Int: return "Int";
                    case AnimatorControllerParameterType.Bool: return "Bool";
                    case AnimatorControllerParameterType.Trigger: return "Trigger";
                    default: return type.ToString();
                }
            }

            internal Binding(EditorWindow window, ReorderableList list)
            {
                this.window = window;
                this.list = list;
                original = list.drawElementCallback;
                draw = Draw;
                list.drawElementCallback = draw;
                window.Repaint();
            }

            internal bool Current => window && list.drawElementCallback == draw &&
                View.GetValue(window) is object view && ListField.GetValue(view) == list;

            internal void Release()
            {
                if (list.drawElementCallback == draw) list.drawElementCallback = original;
                if (window) window.Repaint();
            }

            private void Draw(Rect row, int index, bool active, bool focused)
            {
                // Give Unity the full, unmodified row for every event, including rename and drag.
                original(row, index, active, focused);
                if (Event.current.type != EventType.Repaint || index < 0 || index >= list.list.Count) return;

                // The visible list can be filtered and sorted differently from controller.parameters.
                var element = list.list[index];
                if (!Parameter.DeclaringType.IsInstanceOfType(element) ||
                    !(Parameter.GetValue(element) is AnimatorControllerParameter parameter)) return;

                const float width = 41f;
                const float gap = 5f;
                var area = new Rect(row.xMax - ReservedWidth - width, row.center.y - 8f, width, 16f);
                badge.text = parameter.name;
                if (row.x + EditorStyles.label.CalcSize(badge).x + gap > area.x) return;

                var rename = Rename.GetValue(original.Target);
                if (rename != null && (int)RenameIndex.GetValue(rename) == index && (bool)IsRenaming.Invoke(rename, null))
                    return;

                label ??= new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleCenter };
                EditorGUI.DrawRect(area, EditorGUIUtility.isProSkin
                    ? new Color(1, 1, 1, 0.08f) : new Color(0, 0, 0, 0.08f));
                badge.tooltip = badge.text;
                badge.text = TypeName(parameter.type);
                GUI.Label(area, badge, label);
            }
        }
    }
}

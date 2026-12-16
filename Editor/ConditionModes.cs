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
    // Change only the serialized row being edited, before Unity applies its own Undo transaction.
    internal sealed class ConditionModes
    {
        private static readonly Type Inspector = Native.GraphType("AnimationStateMachine.AnimatorTransitionInspectorBase");
        private static readonly FieldInfo Rows = Inspector?.GetField("m_ConditionList", Native.Flags);
        private static readonly FieldInfo Controller = Inspector?.GetField("m_Controller", Native.Flags);
        private static readonly List<ConditionModes> Hooks = new List<ConditionModes>();
        private readonly UnityEditor.Editor owner;
        private readonly ReorderableList list;
        private readonly ReorderableList.ElementCallbackDelegate original, draw;

        private ConditionModes(UnityEditor.Editor owner, ReorderableList list)
        {
            this.owner = owner;
            this.list = list;
            original = list.drawElementCallback;
            list.drawElementCallback = draw = Draw;
        }

        internal static void Update()
        {
            if (Rows == null || Controller == null || !AnimationOptions.instance.keepConditionMode)
            {
                Clear();
                return;
            }
            for (int i = Hooks.Count - 1; i >= 0; i--)
            {
                var h = Hooks[i];
                if (h.owner && Rows.GetValue(h.owner) == h.list && h.list.drawElementCallback == h.draw) continue;
                h.Detach();
                Hooks.RemoveAt(i);
            }
            foreach (UnityEditor.Editor owner in Resources.FindObjectsOfTypeAll(Inspector))
                if (Rows.GetValue(owner) is ReorderableList list && ReferenceEquals(list.drawElementCallback?.Target, owner))
                    Hooks.Add(new ConditionModes(owner, list));
        }

        private void Detach()
        {
            if (list.drawElementCallback == draw) list.drawElementCallback = original;
        }

        internal static void Clear()
        {
            foreach (var hook in Hooks) hook.Detach();
            Hooks.Clear();
        }

        internal static bool Supports(AnimatorControllerParameterType type, AnimatorConditionMode mode)
        {
            switch (type)
            {
                case AnimatorControllerParameterType.Bool:
                    return mode == AnimatorConditionMode.If || mode == AnimatorConditionMode.IfNot;
                case AnimatorControllerParameterType.Trigger:
                    return mode == AnimatorConditionMode.If;
                case AnimatorControllerParameterType.Int:
                    if (mode == AnimatorConditionMode.Equals || mode == AnimatorConditionMode.NotEqual) return true;
                    goto case AnimatorControllerParameterType.Float;
                case AnimatorControllerParameterType.Float:
                    return mode == AnimatorConditionMode.Greater || mode == AnimatorConditionMode.Less;
                default: return false;
            }
        }

        private void Draw(Rect area, int index, bool active, bool focused)
        {
            // Unity's searchable dropdown returns its choice on the next GUI pass,
            // which can be Layout or Repaint rather than a pointer event.
            if (!AnimationOptions.instance.keepConditionMode || list.serializedProperty == null || index < 0 || index >= list.serializedProperty.arraySize)
            {
                original(area, index, active, focused);
                return;
            }
            var row = list.serializedProperty.GetArrayElementAtIndex(index);
            var parameter = row.FindPropertyRelative("m_ConditionEvent");
            var mode = row.FindPropertyRelative("m_ConditionMode");
            var before = parameter?.stringValue;
            int value = mode?.intValue ?? 0;
            original(area, index, active, focused);
            if (parameter == null || mode == null || before == parameter.stringValue ||
                !(Controller.GetValue(owner) is AnimatorController controller) || !controller) return;
            foreach (var p in controller.parameters)
                if (p.name == parameter.stringValue && Supports(p.type, (AnimatorConditionMode)value))
                {
                    mode.intValue = value;
                    return;
                }
        }
    }
}

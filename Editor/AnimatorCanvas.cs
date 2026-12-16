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
    internal sealed class AnimatorCanvas
    {
        private static readonly Type GraphGUI = Native.GraphType("GraphGUI");
        private static readonly FieldInfo Origins = GraphGUI?.GetField("m_InitialDragNodePositions", Native.Flags);
        private static readonly FieldInfo Distance = GraphGUI?.GetField("m_DragNodeDistance", Native.Flags);
        private static readonly FieldInfo Position = Native.GraphType("Node")?.GetField("position", Native.Flags);
        private static readonly FieldInfo Nodes = Native.GraphType("Graph")?.GetField("nodes", Native.Flags);
        private static readonly FieldInfo State = Native.GraphType("AnimationStateMachine.StateNode")?.GetField("state", Native.Flags);
        private static readonly FieldInfo Machine = Native.GraphType("AnimationStateMachine.StateMachineNode")?.GetField("stateMachine", Native.Flags);
        private readonly EditorWindow window;
        private readonly IMGUIContainer graph;
        private readonly Action original;
        private readonly Dictionary<AnimatorState, StateInfo> labels = new Dictionary<AnimatorState, StateInfo>();
        private readonly Dictionary<(UnityEngine.Object, string), string> keys =
            new Dictionary<(UnityEngine.Object, string), string>();
        private readonly GUIContent marker = new GUIContent();
        private AnimatorStateMachine scope;
        private bool alt;
        private string pressedNode;
        private readonly NodeStyles styles = new NodeStyles();
        private readonly List<(object node, StateInfo info)> visible = new List<(object, StateInfo)>();
        private GUIStyle title, tiny;
        internal void Dispose() => styles.Clear();
        private double invalidate;
        private int layer;

        internal AnimatorCanvas(EditorWindow window, IMGUIContainer graph, Action original)
        {
            this.window = window;
            this.graph = graph;
            this.original = original;
        }

        internal void Draw()
        {
            var e = Event.current;
            var type = e.type;
            bool paletteGesture = e.alt && !e.shift && !e.control && !e.command;
            string pressed = pressedNode;
            if ((e.isKey && !paletteGesture) || e.rawType == EventType.MouseDown || e.rawType == EventType.MouseUp ||
                e.rawType == EventType.MouseDrag || type == EventType.Ignore || type == EventType.MouseLeaveWindow)
                pressedNode = null;
            if (type == EventType.Layout || Position == null || Nodes == null || State == null || Machine == null)
            {
                original();
                return;
            }
            var gui = Native.Field(window, "stateMachineGraphGUI");
            if (gui == null || Native.Read(window, "activeGraphGUI") != gui)
            {
                original();
                return;
            }
            var settings = AnimationOptions.instance;
            bool ctrl = e.control;
            if (alt != e.alt)
            {
                alt = e.alt;
                window.Repaint();
            }
            // Let Unity handle Alt-drag. Only a matching press and release opens a palette.
            if (paletteGesture && e.button == 0 && settings.individual &&
                (type == EventType.MouseDown || (type == EventType.MouseUp && pressed != null)))
                VisitNodes(settings, true, pressed);

            if (type == EventType.Repaint)
            {
                styles.BeginFrame();
                visible.Clear();
                try
                {
                    VisitNodes(settings, false);
                    if (settings.customBackground || settings.customGrid) DrawBackground(settings);
                    else original();
                }
                finally
                {
                    styles.Restore();
                }
                foreach (var row in visible)
                    DrawLabels((Rect)Position.GetValue(row.node), row.info, settings);
            }
            else original();

            if (type == EventType.MouseDrag && e.type == EventType.Used)
                AdjustDrag(gui, settings, ctrl);
        }

        // DrawGrid is part of Unity's graph pass. Quiet its two line colors only during
        // this repaint and restore them before returning control to any other window.
        private static FieldInfo GridColor(string suffix) =>
            GraphGUI?.GetField("kGrid" + suffix, BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly FieldInfo DarkMinor = GridColor("MinorColorDark"), DarkMajor = GridColor("MajorColorDark"),
            LightMinor = GridColor("MinorColorLight"), LightMajor = GridColor("MajorColorLight");

        private void DrawBackground(AnimationOptions s)
        {
            bool dark = EditorGUIUtility.isProSkin;
            var minor = dark ? DarkMinor : LightMinor;
            var major = dark ? DarkMajor : LightMajor;
            if (minor == null || major == null || !(Native.Read(window, "graphViewport") is Rect view) || view.width <= 0)
            {
                original();
                return;
            }
            var a = (Color)minor.GetValue(null);
            var b = (Color)major.GetValue(null);
            if (s.customBackground) EditorGUI.DrawRect(view, s.background);
            if (!s.customGrid)
            {
                original();
                return;
            }
            float scale = Mathf.Max(0.01f, graph.transform.scale.x);
            bool showMinor = s.Step * scale >= 4f;
            float step = showMinor ? s.Step : s.majorGridSize;
            int subdivisions = showMinor ? s.minorDivisions : 1;
            float pixel = 1f / (scale * EditorGUIUtility.pixelsPerPoint);
            Color Line(int i) => i % subdivisions == 0 ? s.majorLine : s.minorLine;
            for (int x = Mathf.FloorToInt(view.xMin / step); x <= Mathf.CeilToInt(view.xMax / step); x++)
                EditorGUI.DrawRect(new Rect(x * step, view.y, pixel, view.height), Line(x));
            for (int y = Mathf.FloorToInt(view.yMin / step); y <= Mathf.CeilToInt(view.yMax / step); y++)
                EditorGUI.DrawRect(new Rect(view.x, y * step, view.width, pixel), Line(y));
            try
            {
                minor.SetValue(null, Color.clear);
                major.SetValue(null, Color.clear);
                original();
            }
            finally
            {
                minor.SetValue(null, a);
                major.SetValue(null, b);
            }
        }

        internal static Vector2 Snap(Vector2 point, float step, bool enabled, bool ctrl)
        {
            if (enabled == ctrl) return point;
            return new Vector2(Mathf.Round(point.x / step), Mathf.Round(point.y / step)) * step;
        }

        private static void AdjustDrag(object gui, AnimationOptions s, bool ctrl)
        {
            if (s.snap != ctrl && s.Step == 10f) return;
            if (!(Origins?.GetValue(gui) is System.Collections.IDictionary nodes) || nodes.Count == 0 ||
                !(Distance?.GetValue(gui) is Vector2 delta)) return;
            foreach (System.Collections.DictionaryEntry entry in nodes)
            {
                var node = entry.Key;
                var rect = (Rect)Position.GetValue(node);
                Vector2 target = Snap(((Rect)entry.Value).position + delta, s.Step, s.snap, ctrl);
                if (rect.position == target) continue;
                rect.position = target;
                Position.SetValue(node, rect);
                node.GetType().GetMethod("OnDrag", Native.Flags, null, Type.EmptyTypes, null)?.Invoke(node, null);
            }
        }

        private string Key(UnityEngine.Object item, string kind)
        {
            if (!item) return null;
            // The same state machine owns several different nodes (Entry, Exit and Any State).
            var key = (item, kind);
            if (!keys.TryGetValue(key, out string id))
            {
                if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(item, out string guid, out long local) || local == 0)
                    return null;
                keys[key] = id = guid + "/" + local + "/" + kind;
            }
            return id;
        }

        private void VisitNodes(AnimationOptions s, bool picking, string pressed = null)
        {
            var model = Native.Field(window, "stateMachineGraph");
            if (model == null || !(Nodes.GetValue(model) is System.Collections.IList nodes)) return;
            var current = Native.Read(model, "activeStateMachine") as AnimatorStateMachine;
            if (!current || !(Native.Read(window, "graphViewport") is Rect view)) return;
            int index = (int)Native.Read(window, "selectedLayerIndex");
            if (current != scope || layer != index || EditorApplication.timeSinceStartup >= invalidate)
            {
                if (current != scope) keys.Clear();
                labels.Clear();
                scope = current;
                layer = index;
                invalidate = EditorApplication.timeSinceStartup + 0.4;
            }
            var controller = Native.Controller(window);
            var defaultState = current.defaultState;
            var selection = Native.Field(Native.Field(window, "stateMachineGraphGUI"), "selection") as System.Collections.IList;
            for (int i = nodes.Count - 1; i >= 0; i--)
            {
                object node = nodes[i];
                if (node == null) continue;
                var r = (Rect)Position.GetValue(node);
                if (!view.Overlaps(r) || r.width < 1 || r.height < 1) continue;
                if (picking && !r.Contains(Event.current.mousePosition)) continue;
                string kind = node.GetType().Name;
                var state = State.DeclaringType.IsInstanceOfType(node) ? State.GetValue(node) as AnimatorState : null;
                var sm = Machine.DeclaringType.IsInstanceOfType(node) ? Machine.GetValue(node) as AnimatorStateMachine : null;
                UnityEngine.Object item = state ? (UnityEngine.Object)state : sm ? sm : current;
                string key = s.individual && (picking || NodePalette.IsOpen || AnimationData.instance.HasColors) ? Key(item, kind) : null;
                if (picking)
                {
                    if (key == null) return;
                    if (Event.current.type == EventType.MouseDown)
                        pressedNode = key;
                    else if (pressed == key)
                        QueuePalette(key, node, r, item, current, controller, s);
                    return;
                }
                var evt = Event.current;
                if (s.individual && evt.alt && !evt.shift && !evt.control && !evt.command)
                    EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
                Color tint = default;
                bool individual = key != null && AnimationData.instance.TryGet(key, out tint);
                if (key != null && NodePalette.TryPreview(key, out var preview))
                {
                    individual = preview.HasValue;
                    tint = preview.GetValueOrDefault();
                }
                if (!individual && s.customColors)
                {
                    switch (kind)
                    {
                        case "StateNode": tint = state == defaultState ? s.initial : s.normal; break;
                        case "StateMachineNode": tint = s.subMachine; break;
                        case "EntryNode": tint = s.entry; break;
                        case "AnyStateNode": tint = s.any; break;
                        case "ExitNode": tint = s.exit; break;
                    }
                }
                bool details = state && controller && index >= 0 && ((alt && s.altReveal) ||
                    s.showMotion || s.showBehaviours || s.showWD || s.showSpeed || s.showTime || s.showTree || s.showLoop);
                if (!styles.Apply(node, selection?.Contains(node) == true, tint, details, s) || !details) continue;
                if (!labels.TryGetValue(state, out var info))
                    labels[state] = info = new StateInfo(controller, state, index);
                visible.Add((node, info));
            }
        }

        private void QueuePalette(string key, object node, Rect rect, UnityEngine.Object item,
            AnimatorStateMachine machine, AnimatorController controller, AnimationOptions settings)
        {
            var screen = GUIUtility.GUIToScreenRect(rect);
            var caption = (string)Native.Read(node, "title");
            EditorApplication.update += OpenPalette;

            void OpenPalette()
            {
                EditorApplication.update -= OpenPalette;
                if (window && machine && item && settings.individual && Native.Controller(window) == controller)
                    NodePalette.Open(key, caption, screen);
            }
        }

        private static GUIStyle Label(int size) => new GUIStyle(EditorStyles.label)
        {
            alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip,
            padding = new RectOffset(), margin = new RectOffset(), fontSize = size, wordWrap = false
        };

        private void DrawLabels(Rect r, StateInfo info, AnimationOptions s)
        {
            bool all = alt && s.altReveal;
            title ??= Label(12);
            tiny ??= Label(11);
            Color ink = s.customText ? s.nodeText : new Color32(235, 235, 235, 255);
            title.normal.textColor = ink;
            bool flags = all || s.showWD || s.showBehaviours || s.showSpeed || s.showTime;
            bool name = all || s.showMotion;
            bool loop = info.loop && (all || s.showLoop);
            bool icon = info.tree ? all || s.showTree : name && info.motion != null;
            bool two = name || icon || loop;
            float top = r.center.y - 8f, bottom = r.center.y + 8f;
            float width = r.width - (flags ? 86 : 16);
            float center = r.center.x - (flags ? 4 : 0);
            var first = new Rect(center - width / 2, (two ? top : r.center.y) - 8, width, 16);
            GUI.Label(first, info.heading.Get(info.title, title, width), title);
            if (two)
            {
                const float size = 14;
                float space = (icon ? size + 2 : 0) + (loop ? size + 2 : 0);
                tiny.normal.textColor = ink * new Color(1, 1, 1, 0.84f);
                var caption = info.caption.Get(name ? info.motion ?? Text("None") : "", tiny, width - space);
                float length = tiny.CalcSize(caption).x;
                float x = center - (length + space) / 2;
                if (icon)
                {
                    var texture = EditorGUIUtility.ObjectContent(null, info.tree ? typeof(BlendTree) : typeof(AnimationClip)).image;
                    if (texture) GUI.DrawTexture(new Rect(x, bottom - 7, size, size), texture, ScaleMode.ScaleToFit);
                    x += size + 2;
                }
                GUI.Label(new Rect(x, bottom - 8, length + 1, 16), caption, tiny);
                if (loop)
                {
                    var texture = EditorGUIUtility.FindTexture("preAudioLoopOff");
                    if (texture) GUI.DrawTexture(new Rect(x + length + 2, bottom - 7, size, size), texture, ScaleMode.ScaleToFit);
                }
            }

            void Mark(float right, float y, string value, bool on, string tip)
            {
                tiny.normal.textColor = ink * new Color(1, 1, 1, on ? 1 : 0.3f);
                marker.text = value;
                marker.tooltip = tip;
                GUI.Label(new Rect(r.xMax - right - 10, y - 8, 20, 16), marker, tiny);
            }
            if (all || s.showWD) Mark(32, top, "WD", info.wd, "Write Defaults");
            if (all || s.showBehaviours) Mark(12, top, "B", info.behaviour, Text("State Behaviours"));
            if (all || s.showSpeed) Mark(32, bottom, "S", info.speed, Text("Speed Parameter"));
            if (all || s.showTime) Mark(12, bottom, "M", info.time, Text("Motion Time Parameter"));
        }

        private static GUIContent Fit(string text, GUIStyle style, float width)
        {
            var content = new GUIContent(text, text);
            if (style.CalcSize(content).x <= width) return content;
            int low = 0, high = text.Length;
            while (low < high)
            {
                int mid = (low + high + 1) / 2;
                content.text = text.Substring(0, mid) + "…";
                if (style.CalcSize(content).x <= width) low = mid;
                else high = mid - 1;
            }
            if (low > 0 && char.IsHighSurrogate(text[low - 1])) low--;
            content.text = text.Substring(0, low) + "…";
            return content;
        }

        private struct FittedLabel
        {
            private GUIContent content;
            private float width, pixelsPerPoint;

            internal GUIContent Get(string text, GUIStyle style, float available)
            {
                float scale = EditorGUIUtility.pixelsPerPoint;
                if (content == null || content.tooltip != text || width != available || pixelsPerPoint != scale)
                {
                    content = Fit(text, style, available);
                    width = available;
                    pixelsPerPoint = scale;
                }
                return content;
            }
        }

        private sealed class StateInfo
        {
            internal FittedLabel heading, caption;
            internal readonly bool behaviour, wd, time, speed, loop, tree;
            internal readonly string title, motion;
            internal StateInfo(AnimatorController c, AnimatorState state, int layer)
            {
                title = state.name;
                behaviour = c.GetStateEffectiveBehaviours(state, layer)?.Length > 0;
                wd = state.writeDefaultValues;
                time = state.timeParameterActive;
                speed = state.speedParameterActive;
                var m = c.GetStateEffectiveMotion(state, layer);
                motion = m ? m.name : null;
                tree = m is BlendTree;
                loop = m is AnimationClip clip && clip.isLooping;
            }
        }
    }
}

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
    // Keep the version-specific native window lookups together.
    internal static class Native
    {
        internal const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        internal static readonly Type Tool = GraphType("AnimatorControllerTool");
        internal static Type GraphType(string name) => Type.GetType("UnityEditor.Graphs." + name + ", UnityEditor.Graphs");
        internal static object Field(object target, string name) =>
            target?.GetType().GetField(name, Flags)?.GetValue(target);
        internal static object Read(object target, string name) =>
            target?.GetType().GetProperty(name, Flags)?.GetValue(target);
        internal static AnimatorController Controller(EditorWindow window) => Read(window, "animatorController") as AnimatorController;
    }

    [InitializeOnLoad]
    internal sealed class AnimatorSurface
    {
        private static readonly List<AnimatorSurface> Open = new List<AnimatorSurface>();
        private static double next;
        private readonly EditorWindow window;
        private readonly IMGUIContainer editor, graph;
        private readonly Action drawEditor, drawGraph;
        private readonly AnimatorCanvas canvas;
        private object lastRename;
        private int lastIndex = -1;
        private string lastName;
        private AnimatorController previous;
        private int previousLayer = -1;

        static AnimatorSurface()
        {
            if (Application.isBatchMode || Native.Tool == null) return;
            EditorApplication.update += Update;
            EditorApplication.modifierKeysChanged += Repaint;
            AssemblyReloadEvents.beforeAssemblyReload += Clear;
            EditorApplication.quitting += Clear;
        }

        internal static void Repaint()
        {
            foreach (var surface in Open)
                if (surface.window) surface.window.Repaint();
        }

        private static void Clear()
        {
            foreach (var surface in Open) surface.Detach();
            Open.Clear();
            ConditionModes.Clear();
        }

        private static void Update()
        {
            double now = EditorApplication.timeSinceStartup;
            if (now < next || EditorApplication.isUpdating || EditorApplication.isCompiling) return;
            next = now + 0.25;
            for (int i = Open.Count - 1; i >= 0; i--)
            {
                var s = Open[i];
                if (s.window && s.editor.panel != null && Native.Field(s.window, "m_GraphUI") == s.graph) continue;
                s.Detach();
                Open.RemoveAt(i);
            }
            foreach (EditorWindow w in Resources.FindObjectsOfTypeAll(Native.Tool))
            {
                if (Open.Exists(s => s.window == w)) continue;
                if (Native.Field(w, "m_EditorUI") is IMGUIContainer editor && editor.panel != null &&
                    Native.Field(w, "m_GraphUI") is IMGUIContainer graph &&
                    editor.onGUIHandler != null && graph.onGUIHandler != null)
                    Open.Add(new AnimatorSurface(w, editor, graph));
            }
            ConditionModes.Update();
        }

        private AnimatorSurface(EditorWindow w, IMGUIContainer list, IMGUIContainer nodes)
        {
            window = w;
            editor = list;
            graph = nodes;
            drawEditor = list.onGUIHandler;
            drawGraph = nodes.onGUIHandler;
            canvas = new AnimatorCanvas(w, nodes, drawGraph);
            editor.onGUIHandler = DrawEditor;
            graph.onGUIHandler = canvas.Draw;
            w.Repaint();
        }

        private void Detach()
        {
            if (editor.onGUIHandler == DrawEditor) editor.onGUIHandler = drawEditor;
            canvas.Dispose();
            if (graph.onGUIHandler == canvas.Draw) graph.onGUIHandler = drawGraph;
        }

        private bool Layers => Native.Field(window, "m_CurrentEditor") is int tab && tab == 0;

        private void DrawLayerClick()
        {
            if (Event.current.button != 0 ||
                !AnimationOptions.instance.fullWeight || EditorApplication.isPlaying)
            {
                drawEditor();
                return;
            }
            var controller = Native.Controller(window);
            int count = controller ? controller.layers.Length : -1;
            drawEditor();
            if (controller && controller == Native.Controller(window))
                SetAddedWeight(controller, count);
        }

        internal static void SetAddedWeight(AnimatorController controller, int count)
        {
            var layers = controller.layers;
            if (count < 1 || layers.Length != count + 1 || layers[count].defaultWeight == 1f) return;
            // Unity already recorded the layer addition in this undo group.
            layers[count].defaultWeight = 1f;
            controller.layers = layers;
        }

        private void DrawEditor()
        {
            var e = Event.current;
            if (e.type == EventType.MouseUp && Layers)
            {
                DrawLayerClick();
                return;
            }
            if (e.type != EventType.Repaint && e.type != EventType.KeyDown &&
                e.type != EventType.ValidateCommand && e.type != EventType.ExecuteCommand)
            {
                drawEditor();
                return;
            }
            bool layers = Layers;
            var view = Native.Field(window, layers ? "m_LayerEditor" : "m_ParameterEditor");
            var controller = Native.Controller(window);
            var list = Native.Field(view, layers ? "m_LayerList" : "m_ParameterList") as ReorderableList;
            if (controller && list != null)
            {
                var rename = Native.Read(view, "renameOverlay");
                bool editing = rename?.GetType().GetMethod("IsRenaming", Native.Flags)?.Invoke(rename, null) is true;
                if (layers && !editing && !EditorGUIUtility.editingTextField && list.HasKeyboardControl() &&
                    list.index >= 0 && list.index < list.count && !EditorApplication.isPlayingOrWillChangePlaymode &&
                    EditorWindow.focusedWindow == window)
                    HandleLayerKey(controller, list, rename, e);
                if (e.type == EventType.Repaint)
                    Reveal(controller, view, list, layers, editing ? rename : null);
            }
            drawEditor();
        }

        private static string LayerCommand(Event e)
        {
            const EventModifiers keys = EventModifiers.Shift | EventModifiers.Alt | EventModifiers.Control | EventModifiers.Command;
            var modifiers = e.modifiers & keys;
            var action = Application.platform == RuntimePlatform.OSXEditor ? EventModifiers.Command : EventModifiers.Control;
            if (e.type == EventType.ValidateCommand || e.type == EventType.ExecuteCommand)
                return modifiers == EventModifiers.None || modifiers == action ? e.commandName : null;
            if (e.type != EventType.KeyDown) return null;
            if (modifiers == EventModifiers.None && e.keyCode == KeyCode.F2) return "Rename";
            if (modifiers != action) return null;
            switch (e.keyCode)
            {
                case KeyCode.C: return "Copy";
                case KeyCode.V: return "Paste";
                case KeyCode.D: return "Duplicate";
                default: return null;
            }
        }

        private void HandleLayerKey(AnimatorController controller, ReorderableList list, object rename, Event e)
        {
            var settings = AnimationOptions.instance;
            int index = list.index;
            string command = LayerCommand(e);
            if (command == "Rename" && e.type == EventType.KeyDown && settings.renameLayer && rename != null)
            {
                var begin = rename.GetType().GetMethod("BeginRename", Native.Flags, null,
                    new[] { typeof(string), typeof(int), typeof(float) }, null);
                if (begin != null && index < controller.layers.Length)
                {
                    begin.Invoke(rename, new object[] { controller.layers[index].name, index, 0f });
                    e.Use();
                    window.Repaint();
                }
                return;
            }
            if (!settings.layerClipboard) return;
            if (command != "Copy" && command != "Duplicate" && command != "Paste") return;
            if (command == "Paste" && !LayerClipboard.Available) return;
            bool execute = e.type != EventType.ValidateCommand;
            e.Use();
            if (!execute) return;
            if (command == "Copy") LayerClipboard.Copy(controller, index);
            else
            {
                int added = LayerClipboard.Paste(controller, command == "Duplicate" ? index : -1);
                if (added < 0) return;
                list.list = controller.layers;
                list.index = added;
                window.GetType().GetProperty("selectedLayerIndex", Native.Flags)?.SetValue(window, added);
            }
            window.Repaint();
        }

        private void Reveal(AnimatorController controller, object view, ReorderableList list, bool layers, object rename)
        {
            int index = rename != null && Native.Read(rename, "userData") is int row ? row : list.index;
            var settings = AnimationOptions.instance;
            string name = rename == null ? null : Native.Read(rename, "originalName") as string;
            bool began = rename != null && (lastRename != rename || index != lastIndex || name != lastName);
            bool changed = previous == controller && previousLayer != index;
            bool ended = rename == null && lastRename != null && previousLayer == index;
            previous = controller;
            previousLayer = layers ? index : -1;
            lastRename = rename;
            lastIndex = index;
            lastName = name;
            if (index < 0 || index >= list.count) return;
            if (layers ? !settings.revealLayers || !(began || changed || ended) :
                !settings.revealParameters || !began || index != list.count - 1) return;
            var field = view.GetType().GetField(layers ? "m_LayerScroll" : "m_ScrollPosition", Native.Flags);
            if (!(field?.GetValue(view) is Vector2 scroll)) return;
            // Unity adds per-row spacing beyond elementHeight and draws the add/search
            // toolbar inside the same IMGUI container. Let its scroll view clamp the end.
            float content = list.GetHeight();
            float stride = (content - list.headerHeight - list.footerHeight) / list.count;
            float top = list.headerHeight + index * stride;
            float bottom = top + stride + 4;
            float height = editor.contentRect.height - EditorStyles.toolbar.fixedHeight;
            if (index == list.count - 1 && bottom > height) scroll.y = content;
            else if (top < scroll.y) scroll.y = top;
            else if (bottom > scroll.y + height) scroll.y = bottom - height;
            else return;
            field.SetValue(view, scroll);
            window.Repaint();
        }
    }
}

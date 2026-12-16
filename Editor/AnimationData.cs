// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static VRCLearn.AnimationDecorator.Editor.SettingsLocalization;

namespace VRCLearn.AnimationDecorator.Editor
{
    [FilePath("UserSettings/UnityDecorator/AnimationDecorator.Data.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class AnimationData : ScriptableSingleton<AnimationData>
    {
        [Serializable]
        private struct Tint
        {
            public string key;
            public Color color;
        }

        [SerializeField] private List<Tint> colors = new List<Tint>();
        private readonly Dictionary<string, Color> lookup = new Dictionary<string, Color>();
        private void OnEnable()
        {
            Rebuild();
            Undo.undoRedoPerformed += OnUndo;
        }

        private void OnDisable() => Undo.undoRedoPerformed -= OnUndo;

        private void Rebuild()
        {
            lookup.Clear();
            foreach (var tint in colors) lookup[tint.key] = tint.color;
        }

        private void OnUndo()
        {
            bool changed = lookup.Count != colors.Count;
            foreach (var tint in colors)
                if (!lookup.TryGetValue(tint.key, out var value) || tint.color != value) changed = true;
            if (!changed) return;
            Rebuild();
            Persist();
        }

        private void Persist()
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(GetFilePath()));
            Save(true);
            AnimatorSurface.Repaint();
        }

        internal bool HasColors => colors.Count > 0;
        internal bool TryGet(string key, out Color value) => lookup.TryGetValue(key, out value);

        internal void Set(string key, Color? value)
        {
            Undo.IncrementCurrentGroup();
            string label = Text("Node Colors");
            SharedPalette.Remember(value, label);
            bool colored = lookup.TryGetValue(key, out var previous);
            if (colored == value.HasValue && (!colored || previous.Equals(value.Value))) return;
            Undo.RegisterCompleteObjectUndo(this, label);
            colors.RemoveAll(c => c.key == key);
            if (value.HasValue) colors.Add(new Tint { key = key, color = value.Value });
            Rebuild();
            Persist();
        }
    }
}

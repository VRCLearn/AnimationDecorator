// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static VRCLearn.AnimationDecorator.Editor.SettingsLocalization;

namespace VRCLearn.AnimationDecorator.Editor
{
    // Closing an additive scene can discard just its own Undo groups. Store the affected
    // entries in Unity's history so older edits never restore a whole personal data file.
    internal abstract class PersonalUndo<T> : ScriptableSingleton<T> where T : PersonalUndo<T>
    {
        [SerializeField] private string edit;
        [NonSerialized] private string applied;

        protected void OnEnable()
        {
            applied = edit;
            Undo.undoRedoPerformed += Replay;
        }

        protected void OnDisable() => Undo.undoRedoPerformed -= Replay;

        protected static void RecordChange(string label, object before, object after)
        {
            var step = instance;
            step.edit = JsonUtility.ToJson(before);
            Undo.RecordObject(step, label);
            step.edit = JsonUtility.ToJson(after);
            Undo.FlushUndoRecordObjects();
            step.applied = step.edit;
        }

        private void Replay()
        {
            if (edit == applied) return;
            applied = edit;
            Apply(edit);
        }

        protected abstract void Apply(string value);
    }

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

        private sealed class TintUndo : PersonalUndo<TintUndo>
        {
            [Serializable]
            private struct Edit
            {
                public string key;
                public Color color;
                public bool colored;
            }

            internal static void Record(string label, string key, Color? before, Color? after)
            {
                Edit State(Color? value) => new Edit
                {
                    key = key, colored = value.HasValue, color = value.GetValueOrDefault()
                };
                RecordChange(label, State(before), State(after));
            }

            protected override void Apply(string value)
            {
                var edit = JsonUtility.FromJson<Edit>(value);
                AnimationData.instance.Assign(edit.key, edit.colored ? edit.color : (Color?)null);
            }
        }

        private void OnEnable()
        {
            lookup.Clear();
            foreach (var tint in colors) lookup[tint.key] = tint.color;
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
            TintUndo.Record(label, key, colored ? previous : (Color?)null, value);
            Assign(key, value);
        }

        private void Assign(string key, Color? value)
        {
            int index = colors.FindIndex(tint => tint.key == key);
            if (value.HasValue)
            {
                var tint = new Tint { key = key, color = value.Value };
                if (index < 0) colors.Add(tint);
                else colors[index] = tint;
                lookup[key] = value.Value;
            }
            else
            {
                if (index >= 0) colors.RemoveAt(index);
                lookup.Remove(key);
            }
            Persist();
        }
    }
}

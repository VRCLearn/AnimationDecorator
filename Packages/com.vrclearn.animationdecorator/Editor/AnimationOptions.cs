// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.AnimationDecorator.Editor
{
    [FilePath("UserSettings/UnityDecorator/AnimationDecorator.Settings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class AnimationOptions : ScriptableSingleton<AnimationOptions>
    {
        public bool showParameterTypes = true;
        public bool revealParameters = true;
        public bool revealLayers = true;
        public bool renameLayer = true;
        public bool fullWeight = true;
        public bool layerClipboard = true;
        public bool keepConditionMode = true;
        public bool showMotion = true;
        public bool showWD = true;
        public bool showTime = true;
        public bool showSpeed = true;
        public bool showBehaviours = true;
        public bool showTree = true;
        public bool showLoop = true;
        public bool altReveal = true;
        public bool snap = true;
        public bool customGrid = true;
        public int majorGridSize = 100;
        public int minorDivisions = 10;
        internal float Step => customGrid ? majorGridSize / (float)minorDivisions : 10f;
        public Color majorLine = Major, minorLine = Minor;
        public bool customText, customHighlight;
        public Color nodeText = Foreground, highlight = Selection;
        private static Color Major => new Color32(22, 22, 22, 255);
        private static Color Minor => new Color32(34, 34, 34, 255);
        private static Color Foreground => new Color32(235, 235, 235, 255);
        private static Color Selection => new Color32(65, 150, 240, 255);
        public bool customBackground;
        public bool customColors;
        public bool individual = true;
        public Color background, normal, initial, subMachine, entry, exit, any;

        [System.NonSerialized] private string snapshot;

        private void OnEnable()
        {
            if (normal == default && initial == default) ResetColors();
            snapshot = EditorJsonUtility.ToJson(this);
            Undo.undoRedoPerformed += RefreshAfterUndo;
        }

        private void OnDisable() => Undo.undoRedoPerformed -= RefreshAfterUndo;

        private void RefreshAfterUndo()
        {
            if (snapshot != EditorJsonUtility.ToJson(this)) Persist();
        }

        private void ResetColors()
        {
            background = new Color32(40, 40, 40, 255);
            normal = new Color32(112, 133, 165, 255);
            initial = new Color32(229, 149, 61, 255);
            subMachine = new Color32(137, 149, 166, 255);
            entry = new Color32(89, 161, 100, 255);
            exit = new Color32(212, 82, 81, 255);
            any = new Color32(64, 162, 166, 255);
        }

        internal void Restore()
        {
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(this, SettingsLocalization.Text("Restore Default Settings"));
            // Reset only this package's preferences, leaving node data and language intact.
            showParameterTypes = revealParameters = revealLayers = renameLayer = fullWeight = true;
            layerClipboard = keepConditionMode = showMotion = showWD = showTime = showSpeed = true;
            showBehaviours = showTree = showLoop = altReveal = snap = individual = true;
            customGrid = true;
            customText = customHighlight = false;
            majorGridSize = 100;
            minorDivisions = 10;
            majorLine = Major;
            minorLine = Minor;
            nodeText = Foreground;
            highlight = Selection;
            customBackground = customColors = false;
            ResetColors();
            Persist();
        }

        internal void Persist()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(GetFilePath()));
            Save(true);
            snapshot = EditorJsonUtility.ToJson(this);
            AnimatorParameterTypes.Refresh();
            AnimatorSurface.Repaint();
        }
    }
}

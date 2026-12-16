using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VRCLearn.AnimationDecorator.Tests
{
    // Copy into Assets/Editor of a disposable project and invoke PackageSmoke.Run.
    public static class PackageSmoke
    {
        public static void Run()
        {
            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var fetch = typeof(SettingsService).GetMethod("FetchSettingsProviders", flags, null,
                new[] { typeof(SettingsScope) }, null);
            if (fetch == null) throw new MissingMethodException("Cannot enumerate Unity settings providers.");
            var pages = (SettingsProvider[])fetch.Invoke(null, new object[] { SettingsScope.User });
            pages.Single(p => p.settingsPath == "UnityDecorator");
            var page = pages.Single(p => p.settingsPath == "UnityDecorator/AnimationDecorator");
            if (page.guiHandler == null) throw new InvalidOperationException("Missing settings UI.");
            var home = Type.GetType("VRCLearn.AnimationDecorator.Editor.UnityDecoratorHome, VRCLearn.AnimationDecorator.Editor", true);
            var guid = (string)home.GetField("MarkGuid", flags).GetRawConstantValue();
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid)) == null)
                throw new InvalidOperationException("Missing series logo.");
            const string file = "UserSettings/UnityDecorator/AnimationDecorator.Settings.asset";
            var type = home.Assembly.GetType("VRCLearn.AnimationDecorator.Editor.AnimationOptions", true);
            var prefs = (UnityEngine.Object)type.GetProperty("instance", flags | BindingFlags.FlattenHierarchy).GetValue(null);
            const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
            string original = EditorJsonUtility.ToJson(prefs);
            try
            {
                type.GetField("showMotion").SetValue(prefs, false);
                type.GetMethod("Persist", instance).Invoke(prefs, null);
                string custom = File.ReadAllText(file);
                type.GetMethod("Restore", instance).Invoke(prefs, null);
                Undo.FlushUndoRecordObjects();
                string reset = File.ReadAllText(file);
                Undo.PerformUndo();
                if (custom == reset || File.ReadAllText(file) != custom)
                    throw new InvalidOperationException("Undo did not restore custom preferences.");
                Undo.PerformRedo();
                if (File.ReadAllText(file) != reset)
                    throw new InvalidOperationException("Redo did not restore default preferences.");
            }
            finally
            {
                Undo.ClearUndo(prefs);
                EditorJsonUtility.FromJsonOverwrite(original, prefs);
                type.GetMethod("Persist", instance).Invoke(prefs, null);
            }
            var tints = home.Assembly.GetType("VRCLearn.AnimationDecorator.Editor.AnimationData", true);
            var data = (UnityEngine.Object)tints.GetProperty("instance", flags | BindingFlags.FlattenHierarchy).GetValue(null);
            var shared = home.Assembly.GetType("VRCLearn.AnimationDecorator.Editor.SharedPalette", true);
            var recent = shared.GetProperty("LastColor", flags);
            string State() => EditorJsonUtility.ToJson(data);
            string before = State();
            string key = Guid.NewGuid().ToString("N");
            Color tint = new Color32(222, 104, 111, 255);
            tints.GetMethod("Set", instance).Invoke(data, new object[] { key, tint });
            string after = State();
            if (before == after || (Color)recent.GetValue(null) != tint)
                throw new InvalidOperationException("Node tint must update the shared recent color.");
            tints.GetMethod("Set", instance).Invoke(data, new object[] { key, tint });
            Undo.PerformUndo();
            if (State() != before || (Color)recent.GetValue(null) != tint)
                throw new InvalidOperationException("Undo should restore only the node tint and keep the recent color.");
            Undo.PerformRedo();
            if (State() != after || (Color)recent.GetValue(null) != tint)
                throw new InvalidOperationException("Redo should reapply only the node tint.");
            Undo.PerformUndo();
            if (Application.isBatchMode)
                CheckNodeUndo(tints.GetMethod("Set", instance), data, key, tint, recent);
            var surface = home.Assembly.GetType("VRCLearn.AnimationDecorator.Editor.AnimatorSurface", true);
            var command = surface.GetMethod("LayerCommand", flags);
            string Resolve(Event e) => (string)command.Invoke(null, new object[] { e });
            string Key(KeyCode code, EventModifiers modifiers) =>
                Resolve(new Event { type = EventType.KeyDown, keyCode = code, modifiers = modifiers });
            var action = Application.platform == RuntimePlatform.OSXEditor ? EventModifiers.Command : EventModifiers.Control;
            var other = action == EventModifiers.Command ? EventModifiers.Control : EventModifiers.Command;
            if (Key(KeyCode.F2, EventModifiers.FunctionKey) != "Rename" ||
                Key(KeyCode.C, action) != "Copy" || Key(KeyCode.V, action) != "Paste" || Key(KeyCode.D, action) != "Duplicate")
                throw new InvalidOperationException("Layer shortcuts must accept their exact modifiers.");
            foreach (var extra in new[] { EventModifiers.Shift, EventModifiers.Alt, other })
            {
                if (Key(KeyCode.F2, extra) != null || Key(KeyCode.C, action | extra) != null ||
                    Key(KeyCode.V, action | extra) != null || Key(KeyCode.D, action | extra) != null)
                    throw new InvalidOperationException("Unexpected layer command with " + extra);
            }
            if (Key(KeyCode.D, EventModifiers.None) != null || Key(KeyCode.V, other) != null ||
                Resolve(new Event { type = EventType.ExecuteCommand, commandName = "Paste" }) != "Paste")
                throw new InvalidOperationException("Layer command routing changed.");
            Debug.Log("AnimationDecorator settings and logo verified.");
        }

        private static void CheckNodeUndo(MethodInfo set, UnityEngine.Object data, string first, Color tint, PropertyInfo recent)
        {
            const string file = "UserSettings/UnityDecorator/AnimationDecorator.Data.asset";
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/NodeUndo.unity");
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            bool untitled = string.IsNullOrEmpty(active.path);
            if (untitled && (active.isDirty || !EditorSceneManager.SaveScene(active, path)))
                throw new InvalidOperationException("Use a clean batch scene to test node Undo.");
            string later = Guid.NewGuid().ToString("N");
            void Assign(string key, Color? value) => set.Invoke(data, new object[] { key, value });
            try
            {
                Color original = (Color)recent.GetValue(null);
                Assign(first, original.Equals(tint) ? Color.cyan : tint);
                var extra = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                try { Assign(later, original); }
                finally { EditorSceneManager.CloseScene(extra, true); }
                Undo.PerformUndo();
                string remaining = File.ReadAllText(file);
                if (remaining.Contains(first) || !remaining.Contains(later))
                    throw new InvalidOperationException("Undo removed a later node tint.");
                Undo.PerformRedo();
                string restored = File.ReadAllText(file);
                if (!restored.Contains(first) || !restored.Contains(later))
                    throw new InvalidOperationException("Redo did not keep both node tints.");
                if (!original.Equals(recent.GetValue(null)))
                    throw new InvalidOperationException("Redo changed a later selection of the same original color.");
                Assign(later, null);
                Assign(first, null);
            }
            finally
            {
                if (untitled)
                {
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                    AssetDatabase.DeleteAsset(path);
                }
            }
        }
    }
}

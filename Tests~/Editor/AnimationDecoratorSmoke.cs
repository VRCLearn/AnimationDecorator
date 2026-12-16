using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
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
            Debug.Log("AnimationDecorator settings and logo verified.");
        }
    }
}

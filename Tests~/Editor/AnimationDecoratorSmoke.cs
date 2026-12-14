using System;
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
            Debug.Log("AnimationDecorator settings and logo verified.");
        }
    }
}

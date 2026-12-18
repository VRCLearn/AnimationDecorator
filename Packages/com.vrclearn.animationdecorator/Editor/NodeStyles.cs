// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace VRCLearn.AnimationDecorator.Editor
{
    // GUILayout.Window must keep drawing the native frame and live playback indicators.
    // Give only the transient graph nodes a private style for the duration of Repaint.
    internal sealed class NodeStyles
    {
        private static readonly FieldInfo Style = Native.GraphType("Node")?.GetField("style", Native.Flags);
        private static readonly FieldInfo ColorField = Native.GraphType("Node")?.GetField("color", Native.Flags);
        private static readonly FieldInfo Cache = Native.GraphType("Styles")?.GetField("m_NodeStyleCache",
            BindingFlags.Static | BindingFlags.NonPublic);
        private readonly List<(object node, string style, string key, string live)> changes =
            new List<(object, string, string, string)>();
        private readonly Dictionary<(GUIStyle, Color, Color, Color), GUIStyle> variants =
            new Dictionary<(GUIStyle, Color, Color, Color), GUIStyle>();
        private readonly List<Texture2D> textures = new List<Texture2D>();
        private Dictionary<string, GUIStyle> cache;

        private int previousCount;

        internal void BeginFrame()
        {
            // Discard obsolete variants after editing colors or switching controllers.
            if (variants.Count > previousCount + 16) Clear();
        }

        internal bool Apply(object node, bool selected, Color tint, bool details, AnimationOptions s)
        {
            bool outline = s.customHighlight && selected;
            if (!details && !s.customText && !outline && tint.a == 0) return false;
            cache ??= Cache?.GetValue(null) as Dictionary<string, GUIStyle>;
            if (cache == null || !(Style?.GetValue(node) is string shape) || ColorField == null) return false;
            int color = (int)ColorField.GetValue(node);
            string suffix = selected ? " on" : "";
            string source = "flow " + shape + " ";
            var native = GUI.skin.FindStyle(source + (tint.a > 0 ? 0 : color) + suffix);
            if (native == null) return false;
            Color ink = details ? Color.clear : s.customText ? s.nodeText : native.normal.textColor;
            Color border = outline ? s.highlight : Color.clear;
            string alias = "AnimationDecorator" + changes.Count;
            string key = "flow " + alias + " " + color + suffix;
            string live = "flow " + alias + " 1" + suffix;
            changes.Add((node, shape, key, live));
            cache[key] = Variant(native, tint, border, ink);
            if (color != 1 && Application.isPlaying)
            {
                var active = GUI.skin.FindStyle(source + "1" + suffix);
                cache[live] = Variant(active ?? native, Color.clear, border, ink);
            }
            Style.SetValue(node, alias);
            return true;
        }

        internal void Restore()
        {
            foreach (var change in changes)
            {
                Style.SetValue(change.node, change.style);
                cache.Remove(change.key);
                cache.Remove(change.live);
            }
            previousCount = changes.Count;
            changes.Clear();
        }

        private GUIStyle Variant(GUIStyle source, Color tint, Color border, Color ink)
        {
            var key = (source, tint, border, ink);
            if (variants.TryGetValue(key, out var cached)) return cached;
            var style = new GUIStyle(source);
            style.normal.textColor = ink;
            if ((tint.a > 0 || border.a > 0) && source.normal.background)
            {
                style.normal.background = Recolor(source.normal.background, tint, border);
                var scaled = source.normal.scaledBackgrounds ?? System.Array.Empty<Texture2D>();
                for (int i = 0; i < scaled.Length; i++)
                    if (scaled[i]) scaled[i] = Recolor(scaled[i], tint, border);
                style.normal.scaledBackgrounds = scaled;
            }
            variants.Add(key, style);
            return style;
        }

        // Read Unity's nine-slice once per color variant. Keep shadows, alpha and bevel.
        private Texture2D Recolor(Texture2D source, Color tint, Color border)
        {
            int w = source.width, h = source.height;
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false)
                { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            textures.Add(texture);
            var previous = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(w, h);
            try
            {
                Graphics.Blit(source, rt);
                RenderTexture.active = rt;
                texture.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
            }
            var pixels = texture.GetPixels();
            float mid = Mathf.Max(0.01f, pixels[h / 2 * w + w / 2].grayscale);
            for (int i = 0; i < pixels.Length; i++)
            {
                var p = pixels[i];
                if (p.a == 0) continue;
                bool edge = p.b - p.r > 0.15f;
                if (edge && border.a > 0) pixels[i] = new Color(border.r, border.g, border.b, p.a);
                else if (!edge && tint.a > 0)
                {
                    var fill = tint * (p.grayscale / mid);
                    fill.a = p.a;
                    pixels[i] = fill;
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        internal void Clear()
        {
            foreach (var texture in textures) Object.DestroyImmediate(texture);
            textures.Clear();
            variants.Clear();
        }
    }
}

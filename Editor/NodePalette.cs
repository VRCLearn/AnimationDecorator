// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Reflection;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using static VRCLearn.AnimationDecorator.Editor.SettingsLocalization;

namespace VRCLearn.AnimationDecorator.Editor
{
    internal sealed class NodePalette : EditorWindow
    {
        private const int PaletteColumns = 9;
        private const float PaletteWidth = 264f;
        private const float ContentWidth = 248f;
        private const float MaxPaletteHeight = 340f;
        private const float Left = 14f;
        private const float TileSize = 24f;
        private const float TileStep = 26f;
        private const float ArtworkSize = 14f;
        // The centered glyph occupies about two thirds of each padded icon.
        private const float ActionArtworkSize = 16f;
        private const float ColorTilesY = 47f;
        private const float PopupGap = 4f;

        private static readonly Color[] RowColors =
        {
            new Color32(137, 149, 166, 255), new Color32(222, 104, 111, 255),
            new Color32(230, 154, 82, 255), new Color32(221, 196, 102, 255),
            new Color32(130, 181, 107, 255), new Color32(79, 184, 167, 255),
            new Color32(103, 151, 233, 255), new Color32(173, 125, 232, 255)
        };

        private static NodePalette active;
        internal static bool IsOpen => active != null;
        private string key, nodeTitle;
        private Texture2D resetArtwork, addArtwork;
        private Vector2 anchor, pointerPosition, paletteScroll;
        private bool pointerInPalette, choosingPaletteItem, pressingRemoveOption, previewing;
        private Color? preview;
        private Action removePaletteOption;
        private Rect removeMenuRect;

        internal static void Open(string key, string title, Rect screenNode)
        {
            if (active) active.Close();
            var popup = CreateInstance<NodePalette>();
            popup.key = key;
            popup.nodeTitle = title;
            popup.resetArtwork = LoadArtwork("PaletteReset");
            popup.addArtwork = LoadArtwork("PaletteAdd");
            popup.anchor = new Vector2(screenNode.xMax + PopupGap, screenNode.y);
            popup.FitPaletteToAnchor(GetPaletteSize());
            active = popup;
            popup.ShowPopup();
            popup.Focus();
        }

        private static Texture2D LoadArtwork(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Packages/com.vrclearn.animationdecorator/Editor/Icons/" + name + ".png");

        private static float Height => ColorTilesY + Mathf.Ceil((1 + RowColors.Length + SharedPalette.Colors.Count)
            / (float)PaletteColumns) * TileStep + 7f;
        private static Vector2 GetPaletteSize() => new Vector2(PaletteWidth, Mathf.Min(Height, MaxPaletteHeight));

        private void FitPaletteToAnchor(Vector2 size)
        {
            minSize = maxSize = size;
            position = FitPopupToDesktop(anchor, size);
        }

        internal static Rect FitPopupToDesktop(Vector2 anchor, Vector2 size)
        {
            Rect desktop = InternalEditorUtility.GetBoundsOfDesktopAtPoint(anchor);
            float x = Mathf.Clamp(anchor.x, desktop.xMin, Mathf.Max(desktop.xMin, desktop.xMax - size.x));
            float y = Mathf.Clamp(anchor.y, desktop.yMin, Mathf.Max(desktop.yMin, desktop.yMax - size.y));
            return new Rect(new Vector2(x, y), size);
        }

        private void PositionPicker(EditorWindow picker)
        {
            Vector2 size = picker.position.size;
            var besidePalette = new Vector2(position.xMax + PopupGap, position.y);
            Rect beside = FitPopupToDesktop(besidePalette, size);
            picker.position = beside.x >= besidePalette.x
                ? beside
                : FitPopupToDesktop(new Vector2(position.x - size.x - PopupGap, position.y), size);
        }

        internal static bool TryPreview(string target, out Color? color)
        {
            color = null;
            if (!active || !active.previewing || active.key != target) return false;
            color = active.preview;
            return true;
        }

        private void SetPreview(bool enabled, Color? value = null)
        {
            if (previewing == enabled && preview == value) return;
            previewing = enabled;
            preview = value;
            AnimatorSurface.Repaint();
        }

        private void OnEnable()
        {
            hideFlags = HideFlags.DontSave;
            wantsMouseMove = wantsMouseEnterLeaveWindow = true;
            Undo.undoRedoPerformed += Resize;
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= Resize;
            SetPreview(false);
            if (active == this) active = null;
        }

        private void Resize()
        {
            FitPaletteToAnchor(GetPaletteSize());
            Repaint();
        }

        private void OnLostFocus()
        {
            pointerInPalette = false;
            SetPreview(false);
            if (choosingPaletteItem) return;
            EditorApplication.delayCall += () =>
            {
                if (this && focusedWindow != this && !choosingPaletteItem) Close();
            };
        }

        private void OnGUI()
        {
            var evt = Event.current;
            if (string.IsNullOrEmpty(key)) { Close(); return; }
            HandleRemoveMenuInput(evt);
            if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape)
            {
                evt.Use();
                Close();
                return;
            }
            if (evt.isMouse || evt.type == EventType.MouseEnterWindow || evt.type == EventType.ScrollWheel)
            {
                pointerPosition = evt.mousePosition;
                pointerInPalette = true;
                Repaint();
            }
            if (evt.type == EventType.MouseLeaveWindow)
            {
                pointerInPalette = false;
                SetPreview(false);
                Repaint();
            }

            bool hovering = false;
            Color? hovered = null;
            bool selected = AnimationData.instance.TryGet(key, out var current);
            paletteScroll = GUI.BeginScrollView(new Rect(Vector2.zero, position.size), paletteScroll,
                new Rect(0, 0, ContentWidth, Height));
            try
            {
                EditorGUI.LabelField(new Rect(Left, 5, 219, 18), new GUIContent(nodeTitle, nodeTitle), EditorStyles.boldLabel);
                EditorGUI.LabelField(new Rect(Left, 24, 176, 15), Text("Node Color"), EditorStyles.miniBoldLabel);
                if (DrawActionTile(IconTile(224, 22), addArtwork, "Add Color…"))
                    OpenColorPicker(SharedPalette.LastColor);

                var clear = PaletteTile(0, ColorTilesY);
                hovering = CanPreview(clear);
                if (DrawActionTile(clear, resetArtwork, "Clear Node Color", !selected)) Apply(null);
                var colors = SharedPalette.Colors;
                for (int i = 0; i < RowColors.Length + colors.Count; i++)
                {
                    bool custom = i >= RowColors.Length;
                    Color color = custom ? colors[i - RowColors.Length] : RowColors[i];
                    var tile = PaletteTile(i + 1, ColorTilesY);
                    if (CanPreview(tile))
                    {
                        hovering = true;
                        hovered = color;
                    }
                    if (custom) HandleRemoveColorInput(tile, color);
                    if (DrawSwatch(tile, color, selected && current.Equals(color))) Apply(color);
                }
            }
            finally
            {
                GUI.EndScrollView();
            }
            if (evt.type != EventType.Repaint) return;
            SetPreview(hovering, hovered);
            if (removePaletteOption != null)
                EditorStyles.miniButton.Draw(removeMenuRect, new GUIContent(Text("Remove from Palette")),
                    removeMenuRect.Contains(pointerPosition), pressingRemoveOption, false, false);
        }

        private void Apply(Color? tint)
        {
            AnimationData.instance.Set(key, tint);
            if (tint.HasValue)
            {
                Undo.RecordObject(SharedPalette.Owner, Text("Node Colors"));
                SharedPalette.SaveChanges(tint.Value);
            }
            Close();
            GUIUtility.ExitGUI();
        }

        private void OpenColorPicker(Color initial)
        {
            // Unity exposes ColorField publicly, but opening its picker from a button uses this overload.
            Type pickerType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ColorPicker", true);
            Type[] parameters = { typeof(Action<Color>), typeof(Color), typeof(bool), typeof(bool) };
            MethodInfo show = pickerType.GetMethod("Show", parameters);
            Color chosen = initial;
            Action<Color> onColorChanged = color => chosen = color;
            choosingPaletteItem = true;
            SetPreview(false);
            try
            {
                show.Invoke(null, new object[] { onColorChanged, initial, false, false });
            }
            catch
            {
                choosingPaletteItem = false;
                throw;
            }

            var picker = (EditorWindow)pickerType.GetProperty("instance").GetValue(null);
            PositionPicker(picker);
            EditorApplication.update += FinishColorSelection;
            GUIUtility.ExitGUI();

            void FinishColorSelection()
            {
                if (picker != null)
                {
                    return;
                }

                EditorApplication.update -= FinishColorSelection;
                // Escape restores the original color through the same callback before closing.
                Color32 selected = chosen;
                if (this && !((Color32)initial).Equals(selected))
                {
                    AddPaletteColor(selected);
                }

                ResumeAfterPicker();
            }
        }

        private void ResumeAfterPicker()
        {
            if (this != null)
            {
                choosingPaletteItem = false;
                Vector2 size = GetPaletteSize();
                if (position.size != size)
                {
                    FitPaletteToAnchor(size);
                }
                Focus();
                // Unity's color picker can leave its text editing flag set after Escape.
                // This palette has no text fields. Release it only while we own focus.
                if (focusedWindow == this) EditorGUIUtility.editingTextField = false;
                Repaint();
            }
        }

        private static void AddPaletteColor(Color32 selected)
        {
            var colors = SharedPalette.Colors;
            int preset = Array.FindIndex(RowColors, entry => ((Color32)entry).Equals(selected));
            int saved = colors.FindIndex(entry => ((Color32)entry).Equals(selected));
            bool isNew = preset < 0 && saved < 0;
            Color color = preset >= 0 ? RowColors[preset] : saved >= 0 ? colors[saved] : (Color)selected;
            if (!isNew && color.Equals(SharedPalette.LastColor))
                return;

            Undo.IncrementCurrentGroup();
            Undo.RegisterCompleteObjectUndo(SharedPalette.Owner, Text("Add Color…"));
            if (isNew)
                colors.Add(color);
            SharedPalette.SaveChanges(color);
        }

        private bool CanPreview(Rect tile)
        {
            return Event.current.type == EventType.Repaint && !choosingPaletteItem &&
                removePaletteOption == null && IsTileHovered(tile);
        }

        private bool IsTileHovered(Rect tile)
        {
            return pointerInPalette && tile.Contains(pointerPosition + paletteScroll);
        }

        private void HandleRemoveColorInput(Rect tile, Color color)
        {
            Event evt = Event.current;
            if (evt.type != EventType.MouseDown || evt.button != 1 || !tile.Contains(evt.mousePosition))
            {
                return;
            }

            Vector2 point = evt.mousePosition - paletteScroll;
            Vector2 size = EditorStyles.miniButton.CalcSize(new GUIContent(Text("Remove from Palette")));
            size.x += 16f;
            size.y = TileSize;
            float x = Mathf.Clamp(point.x, 0f, Mathf.Max(0f, position.width - size.x));
            float y = Mathf.Clamp(point.y + 4f, 0f, Mathf.Max(0f, position.height - size.y));
            removeMenuRect = new Rect(new Vector2(x, y), size);
            removePaletteOption = () => ConfirmRemoveColor(color);
            evt.Use();
            Repaint();
        }

        private void ConfirmRemoveColor(Color color)
        {
            if (this == null)
            {
                return;
            }

            choosingPaletteItem = true;
            try
            {
                string message = Text("Remove this swatch from the shared palette? Existing colors will be kept.");
                if (EditorUtility.DisplayDialog(Text("Remove from Palette"),
                    message, Text("Remove"), Text("Cancel")))
                {
                    RemovePaletteColor(color);
                }
            }
            finally
            {
                ResumeAfterPicker();
            }
        }

        private static void RemovePaletteColor(Color color)
        {
            if (!SharedPalette.Colors.Contains(color))
                return;
            Undo.IncrementCurrentGroup();
            Undo.RegisterCompleteObjectUndo(SharedPalette.Owner, Text("Remove from Palette"));
            SharedPalette.Colors.Remove(color);
            SharedPalette.SaveChanges(SharedPalette.LastColor.Equals(color) ? RowColors[0] : SharedPalette.LastColor);
        }

        private void HandleRemoveMenuInput(Event evt)
        {
            if (removePaletteOption == null)
            {
                return;
            }

            if (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape)
            {
                DismissRemoveMenu();
                evt.Use();
                return;
            }

            bool overMenu = removeMenuRect.Contains(evt.mousePosition);
            if (evt.type == EventType.MouseDown)
            {
                if (evt.button == 0 && overMenu)
                {
                    pressingRemoveOption = true;
                    evt.Use();
                    Repaint();
                }
                else
                {
                    DismissRemoveMenu();
                }
                return;
            }

            if (evt.type == EventType.MouseUp && evt.button == 0 && pressingRemoveOption)
            {
                Action remove = removePaletteOption;
                DismissRemoveMenu();
                if (overMenu)
                {
                    EditorApplication.delayCall += () => remove();
                }
                evt.Use();
            }
        }

        private void DismissRemoveMenu()
        {
            removePaletteOption = null;
            pressingRemoveOption = false;
            Repaint();
        }

        private static Rect PaletteTile(int slot, float startY)
        {
            return IconTile(Left + (slot % PaletteColumns) * TileStep, startY + (slot / PaletteColumns) * TileStep);
        }

        private bool DrawSwatch(Rect tile, Color color, bool selected)
        {
            bool clicked = DrawTile(tile, selected, GUIContent.none);
            if (Event.current.type == EventType.Repaint)
            {
                Rect swatch = ArtworkRect(tile);
                Color edge = EditorGUIUtility.isProSkin ? new Color(1f, 1f, 1f, 0.18f) : new Color(0f, 0f, 0f, 0.16f);
                DrawRoundedRect(swatch, edge, 4f);
                DrawRoundedRect(InsetTile(swatch, 1f), color, 3f);
            }
            return clicked;
        }

        private static Rect IconTile(float x, float y)
        {
            return new Rect(x, y, TileSize, TileSize);
        }

        private static Rect ArtworkRect(Rect tile)
        {
            float inset = (TileSize - ArtworkSize) / 2f;
            return new Rect(tile.x + inset, tile.y + inset, ArtworkSize, ArtworkSize);
        }

        private bool DrawActionTile(Rect tile, Texture2D icon, string tooltip, bool selected = false)
        {
            bool clicked = DrawTile(tile, selected, new GUIContent("", Text(tooltip)));
            if (icon && Event.current.type == EventType.Repaint)
            {
                float inset = (TileSize - ActionArtworkSize) / 2;
                GUI.DrawTexture(InsetTile(tile, inset), icon, ScaleMode.ScaleToFit, true, 0,
                    EditorStyles.label.normal.textColor, 0, 0);
            }
            return clicked;
        }

        private bool DrawTile(Rect tile, bool selected, GUIContent tooltip)
        {
            if (Event.current.type == EventType.Repaint)
            {
                bool hovered = IsTileHovered(tile);
                Rect stateRect = InsetTile(tile, 1f);
                if (selected || hovered)
                {
                    // The same selection style Unity uses in its GameObject icon selector.
                    GUIStyle selection = GUI.skin.FindStyle("sv_iconselector_selection");
                    if (selection != null)
                    {
                        Color previous = GUI.color;
                        if (!selected)
                        {
                            GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * 0.65f);
                        }

                        try
                        {
                            selection.Draw(stateRect, GUIContent.none, false, false, false, false);
                        }
                        finally
                        {
                            GUI.color = previous;
                        }
                    }
                    else
                    {
                        EditorStyles.miniButton.Draw(stateRect, GUIContent.none, hovered, false, selected, false);
                    }
                }
            }
            Event evt = Event.current;
            if ((evt.type == EventType.MouseDown || evt.type == EventType.MouseUp) && evt.button != 0)
            {
                return false;
            }
            return GUI.Button(tile, tooltip, GUIStyle.none);
        }

        private static Rect InsetTile(Rect rect, float inset)
        {
            return new Rect(rect.x + inset, rect.y + inset, rect.width - inset * 2f, rect.height - inset * 2f);
        }

        private static void DrawRoundedRect(Rect rect, Color color, float radius)
        {
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, radius);
        }
    }
}

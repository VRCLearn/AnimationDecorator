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
    internal static class LayerClipboard
    {
        private static AnimatorController source;
        private static AnimatorStateMachine machine;
        private static string name;
        internal static bool Available => source && machine;

        internal static void Copy(AnimatorController controller, int index)
        {
            var layer = controller.layers[index];
            source = controller;
            machine = layer.stateMachine;
            name = layer.name;
        }

        internal static int Paste(AnimatorController target, int duplicate)
        {
            try
            {
                var from = duplicate >= 0 ? target : source;
                if (!from) throw new InvalidOperationException(Text("Copy a layer first."));
                var layers = from.layers;
                int index = duplicate >= 0 ? duplicate :
                    Array.FindIndex(layers, l => l.stateMachine == machine && l.name == name);
                if (index < 0 || index >= layers.Length) throw new InvalidOperationException(Text("Copy the layer again."));
                return Clone(from, layers[index], target);
            }
            catch (Exception error)
            {
                EditorUtility.DisplayDialog("AnimationDecorator", error.Message, "OK");
                return -1;
            }
        }

        internal static int Clone(AnimatorController from, AnimatorControllerLayer layer, AnimatorController target)
        {
            if (!AssetDatabase.Contains(target) || !AssetDatabase.IsOpenForEdit(target) || EditorApplication.isPlaying)
                throw new InvalidOperationException(Text("The target controller is read-only."));
            if (layer.syncedLayerIndex >= 0 || !layer.stateMachine)
                throw new InvalidOperationException(Text("Synchronized layers require their source layer."));
            var graph = new LayerGraph();
            graph.Visit(layer.stateMachine);
            var add = new List<AnimatorControllerParameter>();
            var conflicts = new List<string>();
            if (from != target)
            {
                var existing = target.parameters;
                foreach (var p in from.parameters)
                {
                    if (!graph.parameters.Contains(p.name)) continue;
                    var match = Array.Find(existing, candidate => candidate.name == p.name);
                    if (match == null) add.Add(p);
                    else if (match.type != p.type)
                        conflicts.Add(p.name);
                }
            }
            string operation = Text("Paste Layer");
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName(operation);
            try
            {
                string unique = target.MakeUniqueLayerName(layer.name);
                var root = graph.Create(target, layer.stateMachine, unique, operation);
                Undo.RegisterCompleteObjectUndo(target, operation);
                foreach (var p in add) target.AddParameter(p);
                target.AddLayer(new AnimatorControllerLayer
                {
                    name = unique, stateMachine = root, avatarMask = layer.avatarMask,
                    blendingMode = layer.blendingMode, iKPass = layer.iKPass, syncedLayerIndex = -1,
                    defaultWeight = layer.defaultWeight, syncedLayerAffectsTiming = layer.syncedLayerAffectsTiming
                });
                EditorUtility.SetDirty(target);
                Undo.CollapseUndoOperations(group);
                if (conflicts.Count > 0)
                    Debug.LogWarning(Text("Kept target parameters with different types") + ": " + string.Join(", ", conflicts), target);
                return target.layers.Length - 1;
            }
            catch
            {
                Undo.RevertAllDownToGroup(group);
                throw;
            }
            finally { Undo.IncrementCurrentGroup(); }
        }

        // Build the entire reference map before assigning destinations. Cycles and shared
        // blend trees stay inside the copy. External clips, masks and scripts stay shared.
        private sealed class LayerGraph
        {
            private readonly HashSet<UnityEngine.Object> objects = new HashSet<UnityEngine.Object>();
            internal readonly HashSet<string> parameters = new HashSet<string>();

            internal void Visit(UnityEngine.Object item)
            {
                if (!item || !objects.Add(item)) return;
                if (item is AnimatorStateMachine sm)
                {
                    foreach (var state in sm.states) Visit(state.state);
                    foreach (var sub in sm.stateMachines)
                    {
                        Visit(sub.stateMachine);
                        foreach (var transition in sm.GetStateMachineTransitions(sub.stateMachine)) Visit(transition);
                    }
                    foreach (var transition in sm.anyStateTransitions) Visit(transition);
                    foreach (var transition in sm.entryTransitions) Visit(transition);
                    VisitBehaviours(sm.behaviours);
                }
                else if (item is AnimatorState state)
                {
                    if (state.speedParameterActive) parameters.Add(state.speedParameter);
                    if (state.timeParameterActive) parameters.Add(state.timeParameter);
                    if (state.mirrorParameterActive) parameters.Add(state.mirrorParameter);
                    if (state.cycleOffsetParameterActive) parameters.Add(state.cycleOffsetParameter);
                    if (state.motion is BlendTree tree) Visit(tree);
                    foreach (var transition in state.transitions) Visit(transition);
                    VisitBehaviours(state.behaviours);
                }
                else if (item is AnimatorTransitionBase edge)
                {
                    foreach (var condition in edge.conditions) parameters.Add(condition.parameter);
                }
                else if (item is BlendTree tree)
                {
                    if (tree.blendType != BlendTreeType.Direct) parameters.Add(tree.blendParameter);
                    if (tree.blendType != BlendTreeType.Simple1D && tree.blendType != BlendTreeType.Direct)
                        parameters.Add(tree.blendParameterY);
                    foreach (var child in tree.children)
                    {
                        if (tree.blendType == BlendTreeType.Direct) parameters.Add(child.directBlendParameter);
                        if (child.motion is BlendTree nested) Visit(nested);
                    }
                }
            }

            private void VisitBehaviours(StateMachineBehaviour[] behaviours)
            {
                foreach (var behaviour in behaviours)
                {
                    if (!behaviour) throw new InvalidOperationException(Text("Missing state behaviour."));
                    Visit(behaviour);
                }
            }

            internal AnimatorStateMachine Create(AnimatorController target, AnimatorStateMachine root,
                string name, string operation)
            {
                var copies = new Dictionary<UnityEngine.Object, UnityEngine.Object>();
                try
                {
                    foreach (var item in objects)
                    {
                        // Animator sub-assets contain strong native references that Instantiate
                        // attempts to remap before the rest of the graph exists.
                        var copy = item is StateMachineBehaviour
                            ? ScriptableObject.CreateInstance(item.GetType())
                            : (UnityEngine.Object)Activator.CreateInstance(item.GetType());
                        copies.Add(item, copy);
                        EditorUtility.CopySerialized(item, copy);
                        copy.name = item == root ? name : item.name;
                        copy.hideFlags = item.hideFlags;
                        AssetDatabase.AddObjectToAsset(copy, target);
                    }
                    foreach (var copy in copies.Values)
                    {
                        using var serialized = new SerializedObject(copy);
                        var it = serialized.GetIterator();
                        while (it.Next(true))
                        {
                            if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                            var reference = it.objectReferenceValue;
                            if (reference && copies.TryGetValue(reference, out var remapped))
                                it.objectReferenceValue = remapped;
                        }
                        serialized.ApplyModifiedPropertiesWithoutUndo();
                        EditorUtility.SetDirty(copy);
                    }
                }
                catch
                {
                    // No creation undo record exists until every reference is remapped.
                    foreach (var copy in copies.Values)
                        if (copy) UnityEngine.Object.DestroyImmediate(copy, true);
                    throw;
                }
                // Record the final graph, never the temporary references into the source.
                foreach (var copy in copies.Values) Undo.RegisterCreatedObjectUndo(copy, operation);
                return (AnimatorStateMachine)copies[root];
            }
        }
    }
}

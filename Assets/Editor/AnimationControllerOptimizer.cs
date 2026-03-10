using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Collections.Generic;
using System.Linq;

namespace TechnicalArtPipeline.Editor
{
    /// <summary>
    /// Report on animator controllers for mobile constraints: state count,
    /// parameters, and transition count. Supports reusable controller audits.
    /// </summary>
    public class AnimationControllerOptimizer : EditorWindow
    {
        private Vector2 _scroll;
        private List<ControllerEntry> _entries = new List<ControllerEntry>();

        private struct ControllerEntry
        {
            public string Name;
            public string Path;
            public int LayerCount;
            public int StateCount;
            public int ParamCount;
            public int TransitionCount;
        }

        [MenuItem("Technical Art/Animation Controller Optimizer")]
        public static void ShowWindow()
        {
            var w = GetWindow<AnimationControllerOptimizer>("Animator Audit");
            w.minSize = new Vector2(440, 260);
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void OnGUI()
        {
            GUILayout.Label("Animation Controller Report (Mobile)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Use for mobile: keep state count and transitions low; share controllers where possible.",
                MessageType.Info);
            EditorGUILayout.Space(4);

            if (GUILayout.Button("Refresh"))
                Refresh();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var e in _entries.OrderByDescending(x => x.StateCount))
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(e.Name, GUILayout.Width(180));
                EditorGUILayout.LabelField($"States: {e.StateCount}", GUILayout.Width(72));
                EditorGUILayout.LabelField($"Params: {e.ParamCount}", GUILayout.Width(72));
                EditorGUILayout.LabelField($"Trans: {e.TransitionCount}", GUILayout.Width(60));
                if (GUILayout.Button("Select", GUILayout.Width(50)))
                {
                    var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(e.Path);
                    if (ctrl != null) Selection.activeObject = ctrl;
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();
        }

        private void Refresh()
        {
            _entries.Clear();
            var guids = AssetDatabase.FindAssets("t:AnimatorController");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
                if (ctrl == null) continue;

                int states = 0;
                int transitions = 0;
                foreach (var layer in ctrl.layers)
                {
                    if (layer.stateMachine != null)
                    {
                        states += CountStates(layer.stateMachine);
                        transitions += CountTransitions(layer.stateMachine);
                    }
                }
                _entries.Add(new ControllerEntry
                {
                    Name = ctrl.name,
                    Path = path,
                    LayerCount = ctrl.layers.Length,
                    StateCount = states,
                    ParamCount = ctrl.parameters.Length,
                    TransitionCount = transitions
                });
            }
        }

        private static int CountStates(AnimatorStateMachine sm)
        {
            int n = sm.states.Length;
            foreach (var child in sm.stateMachines)
                n += CountStates(child.stateMachine);
            return n;
        }

        private static int CountTransitions(AnimatorStateMachine sm)
        {
            int n = 0;
            foreach (var state in sm.states)
            {
                if (state.state != null)
                    n += state.state.transitions.Length;
            }
            foreach (var child in sm.stateMachines)
                n += CountTransitions(child.stateMachine);
            return n;
        }
    }
}

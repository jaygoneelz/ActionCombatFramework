using UnityEngine;
using UnityEditor;
using ActionCombat.Player;
using ActionCombat.AI;
using ActionCombat.Core.StateMachine;
using SM = ActionCombat.Core.StateMachine.StateMachine;

namespace ActionCombat.EditorTools
{
    public class StateMachineDebugWindow : EditorWindow
    {
        private SM trackedStateMachine;
        private string trackedName = "No selection";
        private Vector2 scrollPosition;
        private bool autoTrackSelection = true;
        private bool showTransitions = true;
        private bool showHistory = true;

        private GUIStyle sectionStyle;
        private GUIStyle stateStyle;
        private GUIStyle metricLabelStyle;
        private GUIStyle metricValueStyle;
        private bool stylesReady;

        [MenuItem("Window/ActionCombat/State Machine Debugger")]
        public static void ShowWindow()
        {
            var window = GetWindow<StateMachineDebugWindow>("SM Debugger");
            window.minSize = new Vector2(360, 440);
        }

        private void OnEnable()
        {
            EditorApplication.update += Repaint;
        }

        private void OnDisable()
        {
            EditorApplication.update -= Repaint;
        }

        private void InitialiseStyles()
        {
            if (stylesReady && sectionStyle != null && stateStyle != null && metricLabelStyle != null && metricValueStyle != null) return;

            sectionStyle = new GUIStyle(EditorStyles.miniBoldLabel)
            {
                fontSize = 10,
                normal = { textColor = new Color(0.45f, 0.78f, 1f) }
            };
            stateStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 22,
                normal = { textColor = Color.white }
            };
            metricLabelStyle = new GUIStyle(EditorStyles.miniLabel)
            {
                normal = { textColor = new Color(0.6f, 0.66f, 0.74f) }
            };
            metricValueStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.92f, 0.96f, 1f) }
            };
            stylesReady = true;
        }

        private void OnGUI()
        {
            InitialiseStyles();
            DrawToolbar();

            if (autoTrackSelection && Selection.activeGameObject != null)
                TryTrackGameObject(Selection.activeGameObject);

            if (!Application.isPlaying)
            {
                DrawEmptyState("Enter Play Mode", "Select a Player or Enemy to inspect live state changes.");
                return;
            }

            if (trackedStateMachine == null)
            {
                DrawEmptyState("No actor selected", "Choose a Player or Enemy in the Hierarchy to begin tracking.");
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            EditorGUILayout.Space(8);
            DrawLiveHeader();
            EditorGUILayout.Space(8);
            DrawStateCard();

            if (showTransitions)
            {
                EditorGUILayout.Space(10);
                DrawTransitions();
            }

            if (showHistory)
            {
                EditorGUILayout.Space(10);
                DrawHistory();
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            autoTrackSelection = GUILayout.Toggle(autoTrackSelection, "Auto-track", EditorStyles.toolbarButton, GUILayout.Width(82));
            showTransitions = GUILayout.Toggle(showTransitions, "Transitions", EditorStyles.toolbarButton, GUILayout.Width(82));
            showHistory = GUILayout.Toggle(showHistory, "History", EditorStyles.toolbarButton, GUILayout.Width(62));
            GUILayout.FlexibleSpace();
            GUILayout.Label(Application.isPlaying ? "LIVE" : "OFFLINE", EditorStyles.miniLabel, GUILayout.Width(44));
            EditorGUILayout.EndHorizontal();
        }

        private void DrawLiveHeader()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("LIVE STATE MONITOR", sectionStyle);
            GUILayout.FlexibleSpace();
            Color oldColor = GUI.color;
            GUI.color = new Color(0.25f, 0.95f, 0.56f);
            GUILayout.Label("LIVE", EditorStyles.miniBoldLabel, GUILayout.Width(28));
            GUI.color = oldColor;
            EditorGUILayout.EndHorizontal();
            GUILayout.Label(trackedName, EditorStyles.boldLabel);
            EditorGUILayout.EndVertical();
        }

        private void DrawStateCard()
        {
            string current = trackedStateMachine.CurrentState?.Name ?? "None";
            string previous = trackedStateMachine.PreviousState?.Name ?? "None";
            Color originalColor = GUI.backgroundColor;
            GUI.backgroundColor = GetStateColor(current);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUI.backgroundColor = originalColor;
            GUILayout.Label("CURRENT STATE", sectionStyle);
            GUILayout.Label(current, stateStyle, GUILayout.Height(30));
            EditorGUILayout.BeginHorizontal();
            DrawMetric("PREVIOUS", previous);
            DrawMetric("TIME", trackedStateMachine.TimeInCurrentState.ToString("F2") + "s");
            DrawMetric("EVENTS", trackedStateMachine.TransitionHistory.Count.ToString());
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        private void DrawMetric(string label, string value)
        {
            EditorGUILayout.BeginVertical(GUILayout.MinWidth(72));
            GUILayout.Label(label, metricLabelStyle);
            GUILayout.Label(value, metricValueStyle);
            EditorGUILayout.EndVertical();
        }

        private void DrawTransitions()
        {
            GUILayout.Label("AVAILABLE TRANSITIONS", sectionStyle);
            if (!(trackedStateMachine.CurrentState is State state) || state.Transitions.Count == 0)
            {
                EditorGUILayout.HelpBox("No transitions are available from this state.", MessageType.None);
                return;
            }

            foreach (var transition in state.Transitions)
            {
                bool isReady = false;
                try
                {
                    isReady = transition.Condition();
                }
                catch
                {
                    // Conditions can be briefly unavailable while Unity changes frames.
                }

                Color previousColor = GUI.backgroundColor;
                GUI.backgroundColor = isReady ? new Color(0.22f, 0.78f, 0.4f) : new Color(0.32f, 0.36f, 0.45f);
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                GUI.backgroundColor = previousColor;

                Color previousTextColor = GUI.color;
                GUI.color = isReady ? new Color(0.25f, 1f, 0.56f) : new Color(0.62f, 0.67f, 0.76f);
                GUILayout.Label(isReady ? "READY" : "WAIT", EditorStyles.miniBoldLabel, GUILayout.Width(42));
                GUI.color = previousTextColor;

                GUILayout.Label(transition.Name, EditorStyles.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label("> " + transition.TargetState.Name, EditorStyles.miniBoldLabel, GUILayout.Width(100));
                EditorGUILayout.EndHorizontal();
            }
        }

        private void DrawHistory()
        {
            GUILayout.Label("RECENT TRANSITIONS", sectionStyle);
            var history = trackedStateMachine.TransitionHistory;
            if (history.Count == 0)
            {
                EditorGUILayout.HelpBox("No transitions recorded yet.", MessageType.None);
                return;
            }

            int first = Mathf.Max(0, history.Count - 10);
            for (int index = history.Count - 1; index >= first; index--)
            {
                var record = history[index];
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                GUILayout.Label(record.Time.ToString("F1") + "s", EditorStyles.miniLabel, GUILayout.Width(40));
                GUILayout.Label(record.FromState + " > " + record.ToState, EditorStyles.label);
                GUILayout.FlexibleSpace();
                GUILayout.Label(record.Reason, EditorStyles.miniLabel, GUILayout.Width(88));
                EditorGUILayout.EndHorizontal();
            }
        }

        private void DrawEmptyState(string title, string detail)
        {
            EditorGUILayout.Space(24);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            GUILayout.Label(title, stateStyle, GUILayout.Height(34));
            GUILayout.Label(detail, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndVertical();
        }

        private static Color GetStateColor(string stateName)
        {
            if (stateName.Contains("LightAttack")) return new Color(0.98f, 0.58f, 0.18f);
            if (stateName.Contains("HeavyAttack")) return new Color(1f, 0.28f, 0.22f);
            if (stateName.Contains("Dodge")) return new Color(0.2f, 0.78f, 1f);
            if (stateName.Contains("Block")) return new Color(0.58f, 0.5f, 1f);
            if (stateName.Contains("Stagger")) return new Color(0.92f, 0.28f, 0.78f);
            if (stateName.Contains("Dead")) return new Color(0.38f, 0.4f, 0.45f);
            return new Color(0.26f, 0.82f, 0.5f);
        }

        private void TryTrackGameObject(GameObject gameObject)
        {
            var player = gameObject.GetComponent<PlayerController>();
            if (player != null)
            {
                trackedStateMachine = player.DebugStateMachine;
                trackedName = gameObject.name + " / Player";
                return;
            }

            var enemy = gameObject.GetComponent<EnemyController>();
            if (enemy != null)
            {
                trackedStateMachine = enemy.DebugStateMachine;
                trackedName = gameObject.name + " / Enemy";
            }
        }
    }
}

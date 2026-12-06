using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerInput), typeof(PlayerItemUse))]
public sealed class QuestRunner : MonoBehaviour
{
    private readonly Dictionary<QuestDefinition, int> _progress = new();
    private PlayerInput _input;
    private PlayerItemUse _inventory;
    private QuestDefinition _trackedQuest;
    private string _message;
    private float _messageExpires;
    private GUIStyle _markerStyle;
    private GUIStyle _panelStyle;

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _inventory = GetComponent<PlayerItemUse>();
    }

    internal bool TryInteract()
    {
        if (!isActiveAndEnabled)
            return false;

        var target = FindNearestReachable();
        if (target == null)
            return false;

        var quest = target.Quest;
        int index = GetProgress(quest);
        QuestStep step = quest.GetStep(index);
        if (!target.Matches(step))
        {
            bool completed = index == quest.StepCount;
            ShowMessage(target, completed ? quest.CompletionText : target.LockedMessage);
            return true;
        }

        _progress[quest] = index + 1;
        if (!_inventory.TryExchangeQuestItems(step.RequiredItemId, step.Reward))
        {
            _progress[quest] = index;
            ShowMessage(target, target.LockedMessage);
            return true;
        }

        _trackedQuest = quest;
        ShowMessage(target, step.Response);
        target.ApplySuccess();
        return true;
    }

    private int GetProgress(QuestDefinition quest)
    {
        return _progress.TryGetValue(quest, out int index) ? index : 0;
    }

    private void ShowMessage(QuestInteraction target, string message)
    {
        _message = string.IsNullOrWhiteSpace(message) ? null : $"{target.DisplayName}\n{message}";
        _messageExpires = Time.unscaledTime + 7f;
    }

    private QuestInteraction FindNearestReachable()
    {
        QuestInteraction nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (var target in QuestInteraction.Active)
        {
            if (target.Quest == null ||
                (target.Action == QuestAction.Unlock && GetProgress(target.Quest) == target.Quest.StepCount))
                continue;

            float distance = (target.transform.position - transform.position).sqrMagnitude;
            if (distance <= target.Range * target.Range && distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = target;
            }
        }

        return nearest;
    }

    private QuestInteraction FindObjectiveTarget()
    {
        QuestInteraction nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (var target in QuestInteraction.Active)
        {
            var quest = target.Quest;
            if (quest == null || (_trackedQuest != null && quest != _trackedQuest) ||
                (_trackedQuest == null && target.Action != QuestAction.Talk) ||
                !target.Matches(quest.GetStep(GetProgress(quest))))
                continue;

            float distance = (target.transform.position - transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = target;
            }
        }

        return nearest;
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !_input.isActiveAndEnabled)
            return;

        var objective = FindObjectiveTarget();
        var nearby = FindNearestReachable();
        var quest = _trackedQuest != null ? _trackedQuest : objective?.Quest;
        float panelWidth = Mathf.Min(460f, Screen.width - 24f);
        _panelStyle ??= new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            wordWrap = true,
            padding = new RectOffset(12, 12, 6, 6)
        };
        if (quest != null)
        {
            QuestStep step = quest.GetStep(GetProgress(quest));
            string text = step?.Objective ?? quest.CompletionText;
            GUI.Box(new Rect(Screen.width - panelWidth - 12f, 12f, panelWidth, 66f), $"{quest.Title}\n{text}", _panelStyle);
        }

        if (objective != null && Camera.main is Camera camera)
        {
            Vector3 point = camera.WorldToScreenPoint(objective.MarkerPosition);
            if (point.z > 0f && point.x >= 0f && point.x <= Screen.width && point.y >= 0f && point.y <= Screen.height)
            {
                _markerStyle ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter };
                float distance = Vector3.Distance(transform.position, objective.transform.position);
                string label = $"{objective.DisplayName} · {distance:0} m";
                float width = _markerStyle.CalcSize(new GUIContent(label)).x + 20f;
                GUI.Box(new Rect(Mathf.Clamp(point.x - width / 2f, 0f, Screen.width - width),
                    Screen.height - point.y - 26f, width, 26f), label, _markerStyle);
            }
        }

        float centerX = (Screen.width - panelWidth) / 2f;
        if (_message != null && Time.unscaledTime < _messageExpires)
            GUI.Box(new Rect(centerX, Screen.height - 150f, panelWidth, 84f), _message, _panelStyle);

        if (nearby != null)
        {
            string binding = _input.InputActions.Player.Interact.GetBindingDisplayString(
                group: _input.LastInteractDevice is Gamepad
                    ? "Gamepad" : "Keyboard&Mouse");
            GUI.Box(new Rect(centerX, Screen.height - 58f, panelWidth, 34f),
                $"{binding}  ·  {nearby.DisplayName}");
        }
    }
}

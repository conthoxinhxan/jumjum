using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public sealed class QuestInteraction : MonoBehaviour
{
    [SerializeField] private QuestDefinition _quest;
    [SerializeField] private QuestAction _action;
    [SerializeField] private string _targetId;
    [SerializeField] private string _displayName;
    [SerializeField, Min(0.1f)] private float _range = 2.5f;
    [SerializeField, Min(0f)] private float _markerHeight = 1.6f;
    [SerializeField, TextArea] private string _lockedMessage = "Hãy hoàn thành mục tiêu hiện tại trước.";
    [SerializeField] private GameObject _objectToDisableOnUnlock;
    [SerializeField] private UnityEvent _onUnlocked = new();

    internal static readonly HashSet<QuestInteraction> Active = new();
    internal QuestDefinition Quest => _quest;
    internal QuestAction Action => _action;
    internal string DisplayName => string.IsNullOrWhiteSpace(_displayName) ? gameObject.name : _displayName;
    internal string LockedMessage => _lockedMessage;
    internal Vector3 MarkerPosition => transform.position + Vector3.up * _markerHeight;
    internal float Range => _range;

    private void OnEnable() => Active.Add(this);
    private void OnDisable() => Active.Remove(this);

    internal void Configure(QuestDefinition quest, QuestAction action, string targetId, string displayName,
        float markerHeight, string lockedMessage)
    {
        _quest = quest;
        _action = action;
        _targetId = targetId;
        _displayName = displayName;
        _markerHeight = markerHeight;
        _lockedMessage = lockedMessage;
    }

    internal bool Matches(QuestStep step)
    {
        return step != null && step.Action == _action && string.Equals(_targetId, step.TargetId);
    }

    internal void ApplySuccess()
    {
        if (_action == QuestAction.Collect)
        {
            gameObject.SetActive(false);
        }
        else if (_action == QuestAction.Unlock)
        {
            if (_objectToDisableOnUnlock != null)
                _objectToDisableOnUnlock.SetActive(false);

            _onUnlocked.Invoke();
        }
    }
}

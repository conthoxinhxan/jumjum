using System;
using UnityEngine;

public enum QuestAction
{
    Talk,
    Collect,
    Unlock
}

[Serializable]
public sealed class QuestStep
{
    public QuestAction Action;
    public string TargetId;
    [TextArea] public string Objective;
    [TextArea] public string Response;
    public string RequiredItemId;
    public ItemBase Reward;
}

[CreateAssetMenu(menuName = "Quests/Quest Definition", fileName = "QuestDefinition")]
public sealed class QuestDefinition : ScriptableObject
{
    [SerializeField] private string _title;
    [SerializeField] private QuestStep[] _steps = Array.Empty<QuestStep>();
    [SerializeField] private string _completionText;

    public string Title => _title;
    public int StepCount => _steps.Length;
    public string CompletionText => _completionText;

    public QuestStep GetStep(int index)
    {
        return index >= 0 && index < _steps.Length ? _steps[index] : null;
    }
}

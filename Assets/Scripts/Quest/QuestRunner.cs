using System;
using System.Collections.Generic;

public enum QuestSignal
{
    DialogueFinished,
    Collected,
    DoorOpened,
    EnemyDefeated,
    Interacted
}

[Serializable]
public sealed class QuestObjective
{
    public QuestSignal signal;
    public string targetId;
    public string grantItem;
}

[Serializable]
public sealed class QuestStep
{
    public string id;
    public string description;
    public QuestObjective[] objectives;
    public string[] consumeItems = Array.Empty<string>();
    public string[] grantItems = Array.Empty<string>();
}

[Serializable]
public sealed class QuestData
{
    public string id;
    public string title;
    public QuestStep[] steps;
}

// A runner only handles the current step. The story controls which quest is active.
public sealed class QuestRunner
{
    private readonly HashSet<string> matched = new HashSet<string>(StringComparer.Ordinal);
    private readonly QuestData quest;
    private int stepIndex;

    public QuestStep CurrentStep => IsComplete ? null : quest.steps[stepIndex];
    public bool IsComplete => stepIndex == quest.steps.Length;
    public int MatchedCount => matched.Count;

    internal QuestRunner(QuestData quest, int stepIndex = 0, string[] matchedIds = null)
    {
        this.quest = quest;
        this.stepIndex = stepIndex;
        if (matchedIds != null)
        {
            matched.UnionWith(matchedIds);
        }
    }

    public bool HasMatched(string targetId) => matched.Contains(targetId);

    internal string[] CopyMatchedIds()
    {
        var ids = new string[matched.Count];
        matched.CopyTo(ids);
        Array.Sort(ids, StringComparer.Ordinal);
        return ids;
    }

    internal bool HasCompletedStep(int index) => index < stepIndex;

    internal bool CanReport(QuestSignal signal, string targetId, HashSet<string> items) =>
        FindReportableObjective(signal, targetId, items) != null;

    internal bool Report(QuestSignal signal, string targetId, HashSet<string> items)
    {
        QuestObjective objective = FindReportableObjective(signal, targetId, items);
        if (objective == null)
        {
            return false;
        }

        QuestStep step = CurrentStep;
        matched.Add(objective.targetId);
        GrantObjectiveItem(objective, items);
        if (matched.Count == step.objectives.Length)
        {
            ApplyStepItems(step, items);
            matched.Clear();
            stepIndex++;
        }
        return true;
    }

    private QuestObjective FindReportableObjective(QuestSignal signal, string targetId, HashSet<string> items)
    {
        if (IsComplete || matched.Contains(targetId))
        {
            return null;
        }

        foreach (string requiredItem in CurrentStep.consumeItems)
        {
            if (!items.Contains(requiredItem))
            {
                return null;
            }
        }

        foreach (QuestObjective objective in CurrentStep.objectives)
        {
            if (objective.signal == signal && objective.targetId == targetId)
            {
                return objective;
            }
        }
        return null;
    }

    internal static void GrantObjectiveItem(QuestObjective objective, HashSet<string> items)
    {
        if (!string.IsNullOrEmpty(objective.grantItem))
        {
            items.Add(objective.grantItem);
        }
    }

    internal static void ApplyStepItems(QuestStep step, HashSet<string> items)
    {
        items.ExceptWith(step.consumeItems);
        items.UnionWith(step.grantItems);
    }
}
using UnityEngine;

[CreateAssetMenu(menuName = "Story/Quest Definition", fileName = "QuestDefinition")]
public sealed class QuestDefinition : ScriptableObject
{
    [SerializeField] private QuestData data;

    public QuestData Data => data;
}
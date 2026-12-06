using UnityEngine;

[RequireComponent(typeof(MapController), typeof(Terrain))]
public sealed class QuestSample : MonoBehaviour
{
    [SerializeField] private QuestDefinition _quest;
    [SerializeField] private GameObject _npcModel;
    [SerializeField] private GameObject _pickupModel;
    [SerializeField] private Vector3 _npcOffset = new(0f, 0f, 5f);
    [SerializeField] private Vector3 _pickupOffset = new(9f, 0f, 12f);

    private void Start()
    {
        var spawn = GetComponent<MapController>().SpawnPoint;
        var terrain = GetComponent<Terrain>();
        if (_quest == null || spawn == null || _npcModel == null || _pickupModel == null)
            return;

        var npc = SpawnActor(_npcModel, spawn.TransformPoint(_npcOffset), terrain, 0f, Quaternion.Euler(0f, 180f, 0f));
        npc.Configure(_quest, QuestAction.Talk, "gatekeeper", "Người gác cổng", 2.15f,
            "Hãy tìm Đồng xu cổ ở bãi cỏ rồi mang về cho ta.");

        var pickup = SpawnActor(_pickupModel, spawn.TransformPoint(_pickupOffset), terrain, 0.65f, Quaternion.identity);
        var pickupRenderer = pickup.GetComponentInChildren<MeshRenderer>();
        if (pickupRenderer != null)
        {
            Vector3 size = pickupRenderer.bounds.size;
            float largestSide = Mathf.Max(size.x, size.y, size.z);
            if (largestSide > 0f)
                pickupRenderer.transform.localScale *= 0.45f / largestSide;
        }

        pickup.Configure(_quest, QuestAction.Collect, "old-coin", "Đồng xu cổ", 0.75f,
            "Hãy nói chuyện với Người gác cổng trước.");
    }

    private QuestInteraction SpawnActor(GameObject model, Vector3 position, Terrain terrain, float height,
        Quaternion rotation)
    {
        position.y = terrain.transform.position.y + terrain.SampleHeight(position) + height;
        var actor = new GameObject(model.name);
        actor.transform.SetParent(transform, false);
        actor.transform.SetPositionAndRotation(position, rotation);
        var visual = Instantiate(model, actor.transform, false);
        visual.transform.localPosition = Vector3.zero;
        foreach (var body in visual.GetComponentsInChildren<Rigidbody>())
            body.isKinematic = true;

        foreach (var animator in visual.GetComponentsInChildren<Animator>())
            animator.applyRootMotion = false;

        foreach (var collider in visual.GetComponentsInChildren<Collider>())
            collider.enabled = false;

        return actor.AddComponent<QuestInteraction>();
    }
}

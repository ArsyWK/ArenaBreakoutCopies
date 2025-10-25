using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentEditor", menuName = "AttachmentEditor/Parts/Grip", order = 2)]
public class Grip : ScriptableObject {
    public float ReduceRecoil;
    public float IncreaseHandling;
    public GameObject prefab;
}
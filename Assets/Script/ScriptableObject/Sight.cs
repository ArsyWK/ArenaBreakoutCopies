using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentEditor", menuName = "AttachmentEditor/Parts/Sight", order = 1)]
public class Sight : ScriptableObject
{
    public float ReduceAdsTime;
    public float IncreaseAccuracy;
    public GameObject prefab;
}
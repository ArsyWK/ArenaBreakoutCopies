using UnityEngine;

[CreateAssetMenu(fileName = "AttachmentEditor", menuName = "AttachmentEditor/Parts/Stock", order = 0)]
public class Stock : ScriptableObject
{
    public float ReduceRecoil;
    public float IncreasePrecisionDmg;
    public GameObject prefab;
}
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.XR;
using DG.Tweening;



public class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    public float recoilPitch;
    public float recoilBackwardForce;
    public GameObject Handle;
    public GameObject Mesh;
    public UnityEngine.Vector3 RangeofPos;
    public float offsetX;
    public float offsetY;
    public float offsetZ;
    public UnityEngine.Quaternion currentRotation;
    public int index;


    public static Weapon instance;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        
    }
    private void Start() {
        
    }
    private void Update()
    {
        
    
    }
   


}

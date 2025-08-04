using UnityEngine;


public class Weapon : MonoBehaviour
{   
    [Header("Weapon Settings")]
    public float recoilPitch;
    public float recoilBackwardForce;
    public GameObject Handle; 
    public GameObject Mesh;

    public static Weapon instance;
    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);

    }


}

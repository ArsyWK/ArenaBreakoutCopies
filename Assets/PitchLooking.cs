using System;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class PitchLooking : MonoBehaviour
{
    public Camera cam;
    private Vector2 Mval;
    public Vector2 currentRotation;
    [SerializeField] private float SmoothVal;
    public GameObject Arm;
    public GameObject Inventory;
    public float Xsensivity;
    public float Ysensivity;
    public static PitchLooking instance;
    public float Threshold;
    public Quaternion Offset;
    public Vector3 PosOffset;

    private void Awake()
    {
        cam = this.GetComponent<Camera>();
        if (instance == null) instance = this; else Destroy(instance);

    }

    void Start()
    {


        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }   
   private void Update()
{
    Mval = Player.instance.Mval;
        copyMovement();

    // Only Pitch (around X axis)
        currentRotation.x += (-Mval.y * Ysensivity) * Time.deltaTime;
    currentRotation.x = math.clamp(currentRotation.x, -80f, 80f);

    Quaternion pitchRot = Quaternion.Euler(currentRotation.x, 0f, 0f);

    cam.transform.localRotation = Quaternion.Lerp(
        cam.transform.localRotation,
        pitchRot,
        SmoothVal * Time.deltaTime
    );
}


    void copyMovement()
    {
        Arm.transform.localRotation = transform.localRotation;
        // Inventory.transform.localPosition += Arm.transform.localPosition + (PosOffset);
        // Inventory.transform.localRotation=Arm.transform.localRotation;
        
    }
}

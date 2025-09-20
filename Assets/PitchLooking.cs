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
    public float Xsensivity;
    public float Ysensivity;
    public static PitchLooking instance;
    public float Threshold;
    public Vector3 Offset;
    public Quaternion Look;

    private void Awake()
    {
        cam = this.GetComponent<Camera>();
        if (instance == null) instance = this; else Destroy(instance);

    }

    void Start()
    {


        // Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }   
   private void Update()
{
    Mval = Player.instance.Mval;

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
        transform.position = Player.instance.transform.position + Offset;
    }
}

using System;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class PitchLooking : MonoBehaviour
{
    public Camera cam;
    public bool ADsing = false;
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
    public float AdsSpeed;
    Vector3 temp ;
    public float fieldOfView;

    private void Awake()
    {
        cam = this.GetComponent<Camera>();
        if (instance == null) instance = this; else Destroy(instance);

    }

    void Start()
    {

        temp =  transform.localPosition;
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

    public void Ads()
    {

        if (ADsing == false)
        {
            ADsing = true;
            transform.localPosition = new Vector3(0.1179f, 0.6118f, 0.0039f);
            transform.GetComponent<Camera>().fieldOfView = fieldOfView;
            Vector3.Lerp(transform.position,new Vector3(0.1179f, 0.6118f, 0.0039f),Time.deltaTime*AdsSpeed);
        }
        else
        {
            ADsing = false;
            transform.GetComponent<Camera>().fieldOfView = 58.1f;
            transform.localPosition = temp;
            Vector3.Slerp(transform.position,temp,1);
        }
        
    }
    void copyMovement()
    {
        Arm.transform.localRotation = transform.localRotation;
        // Inventory.transform.localPosition += Arm.transform.localPosition + (PosOffset);
        // Inventory.transform.localRotation=Arm.transform.localRotation;
        
    }
}

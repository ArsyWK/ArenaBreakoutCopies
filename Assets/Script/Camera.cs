using System;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class CameraPov : MonoBehaviour
{
    public Camera cam;
    private Vector2 Mval;
    private Vector2 currentRotation;
    [SerializeField] private float SmoothVal;
    public float Xsensivity;
    public float Ysensivity;
    public static CameraPov instance;
    public float Threshold;
    public Vector3 Offset;

    private void Awake()
    {

        if (instance == null) instance = this; else Destroy(instance);

    }

    void Start()
    {


        // Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        copyMovement();

        Mval = Player.instance.Mval;


        currentRotation.x += (-Mval.y * Ysensivity) * Time.deltaTime;
        currentRotation.y += (Mval.x * Xsensivity) * Time.deltaTime;

        currentRotation.x = math.clamp(currentRotation.x, -80f, 80f);
        var Look = Quaternion.Euler(currentRotation);
        cam.transform.localRotation = Quaternion.Lerp(cam.transform.localRotation, Look, SmoothVal * Time.deltaTime);
        Debug.Log(currentRotation.x + "X Rot");
        Debug.Log(currentRotation.y + "Y Rot");
        Debug.Log(Mval + "Y Rot");


    }
    void copyMovement()
    {
        transform.position = Player.instance.transform.position + Offset;
    }
}

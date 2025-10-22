using System;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class CameraPov : MonoBehaviour
{
    public GameObject cam;
    private Vector2 Mval;
    private Vector2 currentRotation;
    [SerializeField] private float SmoothVal;
    public float Xsensivity;
    public float Ysensivity;
    public static CameraPov instance;
    public float Threshold;
    public Vector3 Offset;
    public Quaternion Look;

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
    Mval = Player.instance.Mval;

    // Only Yaw (around Y axis)
    currentRotation.y += (Mval.x * Xsensivity) * Time.deltaTime;

    Quaternion yawRot = Quaternion.Euler(0f, currentRotation.y, 0f);

    transform.localRotation = Quaternion.Lerp(
        transform.localRotation,
        yawRot,
        SmoothVal * Time.deltaTime
    );
}

    void copyMovement()
    {
        transform.position = Player.instance.transform.position + Offset;
    }
}

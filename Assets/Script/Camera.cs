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
    public float Deaccel;
    public float rotVelX;
    public float rotVelY;



    private void Awake()
    {

        if (instance == null) instance = this; else Destroy(instance);

    }

    void Start()
    {


        // Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    // private void Update()
    // {
    //     var XSens = Xsensivity;
    //     var YSens = Ysensivity;

    //     Mval = Player.instance.Mval;
    //     // currentRotation.x += -Mval.y * Xsensivity ;
    //     // currentRotation.y += Mval.x * Xsensivity;

    //     var XVel = Mval.x * Xsensivity;
    //     var YVel = Mval.x * Xsensivity;


    //     currentRotation.x += -Mval.y != 0f ? -Mval.y * Ysensivity : Mathf.MoveTowards(YVel, 0, Deaccel * Time.deltaTime);
    //     currentRotation.y += Mval.x != 0f ? Mval.x * Xsensivity : Mathf.MoveTowards(XVel, 0, Deaccel * Time.deltaTime);

    //     currentRotation.x = math.clamp(currentRotation.x, -80f, 80f);
    //     var Look = Quaternion.Euler(currentRotation);
    //     cam.transform.localRotation = Quaternion.Lerp(cam.transform.localRotation, Look, SmoothVal * Time.deltaTime);
    //     Debug.Log(currentRotation.x + "X Rot");
    //     Debug.Log(currentRotation.y + "Y Rot");
    //     Debug.Log(Mval + "Y Rot");


    // }
    void Update()
{
    Vector2 Mval = Player.instance.Mval;
    
         rotVelX = Mval.x * Xsensivity;
         rotVelY = Mval.y * Xsensivity;

    // Handle X velocity (yaw)
        if (Mval.x != 0f)
            rotVelY = Mval.x * Xsensivity;
        else
            rotVelY = Mathf.MoveTowards(rotVelY, 0, Deaccel * Time.deltaTime);

    // Handle Y velocity (pitch)
    if (Mval.y != 0f)
        rotVelX = -Mval.y * Ysensivity;
    else
        rotVelX = Mathf.MoveTowards(rotVelX, 0, Deaccel * Time.deltaTime);

    // Apply to rotation angles
    currentRotation.x += rotVelX * Time.deltaTime;
    currentRotation.y += rotVelY * Time.deltaTime;

    // Clamp pitch
    currentRotation.x = Mathf.Clamp(currentRotation.x, -80f, 80f);

    // Apply to camera
    var look = Quaternion.Euler(currentRotation);
    cam.transform.localRotation = Quaternion.Lerp(
        cam.transform.localRotation, look, SmoothVal * Time.deltaTime
    );
}
}

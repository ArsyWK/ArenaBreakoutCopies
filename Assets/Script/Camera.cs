using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class CameraPov : MonoBehaviour
{
    public Camera cam;
    private Vector2 Mval;
    private Vector2 currentRotation;
    [SerializeField]private float SmoothVal;
    public float Xsensivity;
    public float Ysensivity;
    public static CameraPov instance;
   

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
        currentRotation.x += -Mval.y * Xsensivity * Time.deltaTime;
        currentRotation.y += Mval.x * Xsensivity * Time.deltaTime;
        currentRotation.y = math.clamp(currentRotation.y, -80f, 80f);
        var Look = Quaternion.Euler(currentRotation);
        cam.transform.localRotation = Quaternion.Lerp(cam.transform.localRotation, Look, SmoothVal * Time.deltaTime);
        Debug.Log(currentRotation.x + "X Rot");
        Debug.Log(currentRotation.y + "Y Rot");
        Debug.Log(Mval+"Y Rot");
        
        
    }
}

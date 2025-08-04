using UnityEngine;
using System.Linq;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    [System.Flags]
    public enum WeaponState
    {
        None = 0,
        Shooting = 1 << 0,      // 000001
        Reload = 1 << 1,        // 000010
        AimDownSight = 1 << 2,  // 000100
        Holster = 1 << 3,       // 001000
        Hip = 1 << 4,           // 010000
        Running = 1 << 5        // 100000
    }
    
    public WeaponState currentState = WeaponState.Shooting|WeaponState.Reload|WeaponState.AimDownSight|WeaponState.Holster|WeaponState.Hip|WeaponState.Running;
    public static Player instance;



    public bool ArmedPrimary;
    public bool ArmedSecondary;
    public bool ArmedHeavy;
    public bool HoldingPrimary;
    public bool HoldingSecondary;
    public bool HoldingHeavy;


    public GameObject Arm;
    public Camera cam;



    public void disableState(WeaponState flag)
    {
        currentState &= ~flag;
    }
     public void enableState(WeaponState flag)
    {
        currentState |=flag;
    }
    public bool returnState(WeaponState flag)
    {
        return (currentState & flag) != 0;
    }
    PlayerInput _control;

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        disableState(WeaponState.Shooting);
        disableState(WeaponState.Hip);
        disableState(WeaponState.Reload);
        disableState(WeaponState.Running);
        disableState(WeaponState.AimDownSight);
        _control = new PlayerInput();
        _control.Player.Shooting.performed += ctx =>
            {
                Shoot.instance.Shooting();
            };

    }
    private void Start()
    {
        
    }
    private void Update()
    {

    }
    

    
}

using UnityEngine;
using System.Linq;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using UnityEngine.SocialPlatforms;
using System.Collections;


public class Player : MonoBehaviour
{

    public GameObject inventoryFolder;
    public List<GameObject> Inventory;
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

    public WeaponState currentState = WeaponState.Shooting | WeaponState.Reload | WeaponState.AimDownSight | WeaponState.Holster | WeaponState.Hip | WeaponState.Running;
    public static Player instance;

    private Vector2 walkValue;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runningSpeed;

    private Vector3 BackupPos;
    private Quaternion BackupRot;



    private int IndexWeaponList = 0;
    public bool ArmedPrimary ;
    public bool ArmedSecondary ;
    public bool ArmedHeavy ;
    public bool EquipPrimary ;
    public bool EquipSecondary ;
    public bool EquipHeavy ;

    [SerializeField]private Weapon Primary;
    [SerializeField]private Weapon Secondary;
    [SerializeField]private Weapon Heavy;
    public GameObject ArmR;
    public GameObject armRConstraint;
    public GameObject ArmL;
    public GameObject armLConstraint;
    public  Vector2 Mval;
    public Camera cam;
    private PlayerInput _control;
    


    //---------------------

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        
        _control = new PlayerInput();

         _control.Player.CameraFirstPerson.performed += ctx =>
        {
            Mval = ctx.ReadValue<Vector2>();

        };

        
        _control.Player.PrimaryWeaponSwap.performed += ctx =>
            {
                EquipPrimary = EquipPrimary == true ? false : true;

            };
        _control.Player.SecondaryWeaponSwap.performed += ctx =>
            {
                EquipSecondary = EquipSecondary == true ? false : true;

            };
        _control.Player.HeavyWeaponSwap.performed += ctx =>
            {
                EquipHeavy = EquipHeavy == true ? false : true;

            };

        _control.Player.Shooting.performed += ctx =>
            {
                // Debug.Log("fire");
                Shoot.instance.Shooting();
            };
        _control.Player.Shooting.canceled += ctx =>
            {
                // Debug.Log("released fire");
                disableState(WeaponState.Shooting);
            };
        _control.Player.Move.performed += ctx =>
            {
                walkValue = ctx.ReadValue<Vector2>();
            };
        _control.Player.AimDownSight.performed += ctx =>
        {
            Ads.instance.AimDownSight();
        };
        _control.Player.AimDownSight.canceled += ctx =>
        {
            Ads.instance.AimDownSight();
        };
        _control.Player.Running.performed += ctx =>
        {
            enableState(WeaponState.Running);
        };
        _control.Player.Running.canceled += ctx =>
        {
            disableState(WeaponState.Running);
        };
        disableState(WeaponState.Shooting);
        disableState(WeaponState.Holster);
        disableState(WeaponState.Reload);
        disableState(WeaponState.Running);
        disableState(WeaponState.AimDownSight);

    }
    private void OnEnable() {
        _control.Enable();
    }
    void OnDisable()
    {
        _control.Disable();
    }
    private void Start()
    {
        Helperutilities.FolderToListGameobject(inventoryFolder, Inventory);
        
        try
        {
            if (Helperutilities.CheckAvailableElementList(Inventory))
            {
                Primary = Inventory[0].GetComponent<Weapon>(); Primary.transform.parent.gameObject.SetActive(false);
                Secondary = Inventory[1].GetComponent<Weapon>(); Secondary.transform.parent.gameObject.SetActive(false);
                Heavy = Inventory[2].GetComponent<Weapon>(); Heavy.transform.parent.gameObject.SetActive(false);
                
                
            }
        }
        catch
        {
            if (Helperutilities.CheckAvailableElementList(Inventory))
            {
                Primary = Inventory.Select(obj => obj.GetComponent<Weapon>()).FirstOrDefault(w => w.index == 0); Primary.transform.parent.gameObject.SetActive(false);
                Secondary = Inventory.Select(obj => obj.GetComponent<Weapon>()).FirstOrDefault(w => w.index == 1); Secondary.transform.parent.gameObject.SetActive(false);
                Heavy = Inventory.Select(obj => obj.GetComponent<Weapon>()).FirstOrDefault(w => w.index == 2); Heavy.transform.parent.gameObject.SetActive(false);
                ArmedPrimary=true;
                ArmedSecondary = true;
                ArmedHeavy = true;
                
            }
        }
        StartCoroutine(PlayerBehaviourController());

    }
    private void Update()
    {
        
    }


    //-----------------------------

    public PlayerInput getPlayerInput()
    {
        return _control = new PlayerInput();
    }

    public void disableState(WeaponState flag)
    {
        currentState &= ~flag;
    }
    public void enableState(WeaponState flag)
    {
        currentState |= flag;
    }
    public bool returnState(WeaponState flag)
    {
        return (currentState & flag) != 0;
    }
    // private void ActivateWeapon(List<GameObject> WeaponList)
    // {

    //     ArmedPrimary=WeaponList[0]!=null?true:false;
    //     ArmedSecondary = WeaponList[1]!=null?true:false;
    //     ArmedHeavy = WeaponList[2]!=null?true:false;

    //     WeaponList[0].gameObject.SetActive((ArmedPrimary==true && EquipPrimary==true) ? true : false);
    //     WeaponList[1].gameObject.SetActive((ArmedSecondary==true && EquipSecondary==true) ? true : false);
    //     WeaponList[2].gameObject.SetActive((ArmedHeavy==true && EquipHeavy==true) ? true : false);
    // }
    private bool ArmingWeapon(List<GameObject> WeaponList)
    {
        if (WeaponList != null)
        {
            
            foreach (GameObject Weapon in WeaponList)
            {
                GameObject weaponPosRotinfo = Weapon.transform.Find("WeaponPosRot").gameObject;
                bool temp = weaponPosRotinfo != null ? true : false;
                if (temp)
                {
                    Weapon.transform.localPosition = weaponPosRotinfo.transform.position;
                    Weapon.transform.localRotation = weaponPosRotinfo.transform.rotation;
                }
                else
                {
                    Weapon.transform.localPosition = BackupPos;
                    Weapon.transform.localRotation = BackupRot;
                    Debug.Log("Activate Weapon Error!!");
                }
            }
        }
        return true;
       
    }
    IEnumerator PlayerBehaviourController()
    {
        ArmingWeapon(Inventory);
        while (true)
        {
            // if (Helperutilities.CheckAvailableElementList(Inventory))
            // {

            //     ActivateWeapon(Inventory);
               
            // }
            MovementHandler();
            looking();
            yield return null;
        }
        
    }
    private void MovementHandler()
    {
        float speedValue = (currentState & WeaponState.Running) != 0 ? runningSpeed : walkSpeed;
        UnityEngine.Vector3 move = new UnityEngine.Vector3(walkValue.x, 0, walkValue.y);
        UnityEngine.Vector3 local = transform.TransformDirection(move);
        // this.transform.Translate(move * speedValue * Time.deltaTime);
        
    }

    private void looking()
    {
        transform.rotation = CameraPov.instance.transform.rotation;
    }
}

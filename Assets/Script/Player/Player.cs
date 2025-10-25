using UnityEngine;
using System.Linq;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using UnityEngine.SocialPlatforms;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityGLTF.Interactivity.VisualScripting.Export;
using UnityEditor.Rendering.LookDev;
using UnityEditor;
using Unity.Netcode;



public class Player : MonoBehaviour
{

    public GameObject inventoryFolder;
    public List<GameObject> Inventory;
    [System.Flags]
    public enum WeaponState
    {
        None = 0,
        Shooting = 1 << 0,      // 00000001
        Reload = 1 << 1,        // 00000010
        AimDownSight = 1 << 2,  // 00000100
        Holster = 1 << 3,       // 00001000
        Hip = 1 << 4,           // 00010000
        Running = 1 << 5        // 00100000
    }

    public WeaponState currentState = WeaponState.Shooting | WeaponState.Reload | WeaponState.AimDownSight | WeaponState.Holster | WeaponState.Hip | WeaponState.Running;
    //bitwise bool to achieve multiple state with less memory
    public static Player instance;


    [Header("Player's Limb")]
    public GameObject ArmR;
    public GameObject armRConstraint;
    public GameObject ArmL;
    public GameObject armLConstraint;
    public float ViewAngle;

    [Space(10)]
    [Header("Player Walk")]
    [SerializeField] private Vector2 walkValue;
    public float moves;
    [SerializeField] private bool isMoving;
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runningSpeed = 8f;
    [SerializeField] private float speedValue;
    public bool Spacebar;




    [Header("Weapon Related")]
    private int IndexWeaponList = 0;
    public bool ArmedPrimary;
    public bool ArmedSecondary;
    public bool ArmedHeavy;
    public bool EquipPrimary;
    public bool EquipSecondary;
    public bool EquipHeavy;
    [SerializeField] private Vector3 BackupPos;
    [SerializeField] private Quaternion BackupRot;
    [SerializeField] private Weapon Primary;
    [SerializeField] private Weapon Secondary;
    [SerializeField] private Weapon Heavy;



    [Header("Player's Control")]
    public CharacterController controller;
    [SerializeField] private PlayerInput _control;



    [Header("Camera")]
    public Camera cam;
    public float accel;
    public float deaccel;
    public bool DeacellBool;



    [Header("Mouse Related")]
    public Vector2 Mval;
    [SerializeField] private float RotationSpeed;
    [SerializeField] private float ThresholdXMval;
    [SerializeField] private float ThresholdYMval;
    [SerializeField] private float TempX;
    [SerializeField] private float TempY;
    [SerializeField] private float Smooth;
    [SerializeField] private float TempXPitch;
    [SerializeField] private float TempYPitch;


    [Header("DotProduct")]
    private bool Seen;
    public Vector3 Distance;
    public float GizmosLength;

    [Header("Vault Related")]
    public bool canVault;
    [SerializeField] private float MaximumVaultDist;

    [Header("PlayerInfo")]
    [SerializeField]private ulong PlayerNetworkID;





    //---------------------

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
        PlayerNetworkID = GetComponent<NetworkObject>().NetworkObjectId;
        controller = GetComponent<CharacterController>();
        _control = new PlayerInput();

        _control.Player.CameraFirstPerson.performed += ctx =>
       {
           DeacellBool = false;
           Mval = ctx.ReadValue<Vector2>();
       };
        _control.Player.Vault.performed += ctx =>
        {
            Spacebar = Spacebar == true ? false : true;
        };
        _control.Player.CameraFirstPerson.canceled += ctx =>  //For cam Deaccel
       {
           DeacellBool = true;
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
                Debug.Log("fire");
                Shoot.instance.Shooting();
            };
        _control.Player.Shooting.canceled += ctx =>
            {
                // Debug.Log("released fire");
                disableState(WeaponState.Shooting);
            };
        _control.Player.Move.performed += ctx =>
            {
                isMoving = true;
                walkValue = ctx.ReadValue<Vector2>();
            };
        _control.Player.Move.canceled += ctx =>
            {
                isMoving = false;
            };
        _control.Player.AimDownSight.performed += ctx =>
        {
            PitchLooking.instance.Ads();
        };
        _control.Player.AimDownSight.canceled += ctx =>
        {
            PitchLooking.instance.Ads();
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


    private void OnEnable()
    {
        _control.Enable();
    }
    void OnDisable()
    {
        _control.Disable();
    }


    private void Start()
    {
        TempY = CameraPov.instance.Ysensivity;
        TempX = CameraPov.instance.Xsensivity;
        TempYPitch = PitchLooking.instance.Ysensivity;
        TempXPitch = PitchLooking.instance.Xsensivity;
        Helperutilities.FolderToListGameobject(inventoryFolder, Inventory);

        try //check if the weapon is available in Inventory arr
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
                ArmedPrimary = true;
                ArmedSecondary = true;
                ArmedHeavy = true;

            }
        }
        StartCoroutine(PlayerBehaviourController()); //main behaviour

    }
    private void Update()
    {
        if (canVault == true && Spacebar == true)
        {
            Vaulting();
        }

        if (DeacellBool == true) // to set sensivity to 0 if mouseinput not detected
            {
                CameraPov.instance.Xsensivity = 0;
                CameraPov.instance.Ysensivity = 0;
                PitchLooking.instance.Xsensivity = 0;
                PitchLooking.instance.Ysensivity = 0;

            }
            else
            {
                CameraPov.instance.Xsensivity = TempX;
                CameraPov.instance.Ysensivity = TempY;
                PitchLooking.instance.Xsensivity = TempXPitch;
                PitchLooking.instance.Ysensivity = TempYPitch;
            }

        speedValue = (currentState & WeaponState.Running) != 0 ? runningSpeed : walkSpeed;//to check if the player is walking or running, if running then speed = running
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
    private void ActivateWeapon(List<GameObject> WeaponList)//"Switch" weapon, if it equip and the player press 1,2 or 3
    {
        WeaponList[0].transform.parent.gameObject.SetActive(ArmedPrimary && EquipPrimary);
        WeaponList[1].transform.parent.gameObject.SetActive(ArmedSecondary && EquipSecondary);
        WeaponList[2].transform.parent.gameObject.SetActive(ArmedHeavy && EquipHeavy);
    }
    private bool ArmingWeapon(List<GameObject> WeaponList) //detect if the player equipped with weapon in their loadout and also affect the weapon pos rot
    {
        ArmedPrimary = WeaponList[0] != null ? true : false;
        ArmedSecondary = WeaponList[1] != null ? true : false;
        ArmedHeavy = WeaponList[2] != null ? true : false;
        if (WeaponList != null)
        {

            foreach (GameObject Weapon in WeaponList)
            {
                GameObject weaponPosRotinfo = Weapon.transform.Find("WeaponPosRot").gameObject;
                bool temp = weaponPosRotinfo != null ? true : false;
                if (temp)
                {
                    Weapon.transform.localPosition += BackupPos;
                    Weapon.transform.localRotation = BackupRot;
                }
                else
                {
                    Debug.Log("Activate Weapon Error!!");
                }
            }
        }
        return true;

    }
    IEnumerator PlayerBehaviourController()
    {

        while (true)
        {
            ArmingWeapon(Inventory);
            if (Helperutilities.CheckAvailableElementList(Inventory))
            {

                ActivateWeapon(Inventory);

            }

            MovementHandler();
            yield return null;
        }

    }

    private void OnControllerColliderHit(ControllerColliderHit hit)//continous check
     {
        VaultHandler(hit.transform.gameObject);
    }

    private void MovementHandler()
    {

        moves += (isMoving == true ? accel : -deaccel) * Time.deltaTime;
        moves = Mathf.Clamp01(moves);

        UnityEngine.Vector3 move = new UnityEngine.Vector3(walkValue.x, 0, walkValue.y);
        UnityEngine.Vector3 local = transform.TransformDirection(move);
        Vector3 velocity = local * (moves * speedValue);
        Debug.LogError(velocity);
        controller.Move(velocity * Time.deltaTime);
    }

    private void VaultHandler(GameObject Other)
    {
        var front = Helperutilities.isInfront(this.gameObject, Other, 0.9f);
        var Dist = Helperutilities.DistanceBetween(this.gameObject, Other);
        if (Dist < MaximumVaultDist)
        {
            if (front)
            {
                canVault = true;
            }
        }
        
    }
    private void Vaulting()
    {
        //play Anim
    }
    void OnDrawGizmos()// for drawing ray like infront of this char
    {
        Gizmos.color = Seen ? Color.red : Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * GizmosLength);
    }

    ulong GetPlayerNID()
    {
        return PlayerNetworkID;
    }
    void OnCollisionEnter(Collision collision)
    {
        var Area = collision.gameObject.GetComponent<ControlPointNetwork>();
        var NID = GetPlayerNID();
        Area.onPlayerinsideAreaServerRpc(NID);
    }


}

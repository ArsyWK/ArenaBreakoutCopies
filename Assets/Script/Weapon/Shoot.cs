using UnityEngine;
using DG.Tweening;
using System.Runtime.InteropServices;
public class Shoot : MonoBehaviour
{
    
    public GameObject muzzleFlash;
    public static Shoot instance;
    [SerializeField]private float maxRayDistance;
    [SerializeField]private LayerMask Mask;
    public Transform HipWeaponLocation;
    public Transform HipCamLocation;


    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }
    private bool FireRay(out RaycastHit hit)
    {
        Debug.DrawRay(muzzleFlash.transform.position, -muzzleFlash.transform.up * maxRayDistance,Color.green,0.1f);
        var isTrue = Physics.Raycast(muzzleFlash.transform.position, -muzzleFlash.transform.up, out hit, maxRayDistance, Mask);
        Debug.Log(isTrue+"AsShootBool");
        return isTrue;
    }
    public void Shooting()
    {
        if ((Player.instance.currentState & (Player.WeaponState.Hip | Player.WeaponState.AimDownSight)) != 0)
            {
            //from hip or ads to shoot
            if (FireRay(out RaycastHit hitinfo) == true)
            {
                Debug.Log("collide with" + hitinfo.collider.name);
                Debug.DrawLine(muzzleFlash.transform.position, -muzzleFlash.transform.up * maxRayDistance,Color.green,1f);
                Player.instance.enableState(Player.WeaponState.Shooting);
                
            }
        }
        else if ((Player.instance.currentState & Player.WeaponState.Running) != 0)
            {
                if (FireRay(out RaycastHit hitinfo))
                {
                    Debug.Log("collide with" + hitinfo.collider.name);
                    Debug.DrawLine(muzzleFlash.transform.position, -muzzleFlash.transform.up * maxRayDistance,Color.green,1f);
                    Player.instance.enableState(Player.WeaponState.Shooting);
                }
                //from running to shoot
            }
        
        Debug.Log("fIRIED");
    }   
}

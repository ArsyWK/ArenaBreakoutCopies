using UnityEngine;

public class Recoil : MonoBehaviour
{
    public float recoilPitch;
    public float recoilBackwardForce;
    public static Recoil instance;
    public GameObject Weapon;


    

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);

    }

    public void Recoiled(Weapon weapon)
    {
        if ((Player.instance.currentState & (Player.WeaponState.AimDownSight | Player.WeaponState.Shooting)) ==(Player.WeaponState.AimDownSight | Player.WeaponState.Shooting) ||
        ((Player.instance.currentState & (Player.WeaponState.Shooting|Player.WeaponState.Hip)) ==(Player.WeaponState.Shooting|Player.WeaponState.Hip))) 
        { 
            //recoil
        }
    }
}

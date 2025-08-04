using UnityEngine;

public class Recoil : MonoBehaviour
{
    public float recoilPitch;
    public float recoilBackwardForce;
    public static Recoil instance;
    public GameObject Weapon;


    Player.WeaponState WeaponState = Player.instance.currentState;

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);

    }

    public void Recoiled(Weapon weapon)
    {
        if ((WeaponState & (Player.WeaponState.AimDownSight | Player.WeaponState.Shooting)) ==(Player.WeaponState.AimDownSight | Player.WeaponState.Shooting) ||
        ((WeaponState & (Player.WeaponState.Shooting|Player.WeaponState.Hip)) ==(Player.WeaponState.Shooting|Player.WeaponState.Hip))) 
        { 
            //recoil
        }
    }
}

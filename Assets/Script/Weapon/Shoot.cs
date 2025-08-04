using UnityEngine;
using DG.Tweening;
public class Shoot : MonoBehaviour
{
     Player.WeaponState WeaponState = Player.instance.currentState;
    public GameObject muzzleFlash;
    public static Shoot instance;

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);

    }
    public void Shooting(Weapon weapon)
    {
        if ((WeaponState & (Player.WeaponState.Hip | Player.WeaponState.AimDownSight)) != 0)
        {
            if ((WeaponState & Player.WeaponState.Running) != 0)
            {
                //from running to shoot
            }
            else
            {
                //from hip or ads to shoot
            }
        }

    }
}

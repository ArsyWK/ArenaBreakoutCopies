using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;


public class Ads : MonoBehaviour
{
    public Transform AdsCamTransform;
    public Transform AdsWeaponTransform;
    public static Ads instance;
    [SerializeField] private float positionTransitionTime;
    [SerializeField] private float rotationTransitionTime;

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }
    public void AimDownSight()
    {
        if ((Player.instance.currentState & (Player.WeaponState.Hip | Player.WeaponState.Running)) != 0)
        {
            GameObject weapon = Weapon.instance.Mesh;
            DG.Tweening.Sequence dgSequence = DOTween.Sequence();
            dgSequence.Join(weapon.transform.DOMove(AdsWeaponTransform.position, positionTransitionTime))
            .Join(weapon.transform.DORotateQuaternion(AdsWeaponTransform.rotation, rotationTransitionTime))
            .SetEase(Ease.InSine);
            Player.instance.enableState(Player.WeaponState.AimDownSight);
        }
        else if((Player.instance.currentState&Player.WeaponState.AimDownSight)!=0)
        {
            //revert to non ads position
             Debug.Log("Cant Ads");
        }
    }


}

using UnityEngine;
using DG.Tweening;
public class Hip : MonoBehaviour
{
    public Transform HipCamTransform;
    public Transform HipWeaponTransform;
    public static Hip instance;
    [SerializeField] private float positionTransitionTime;
    [SerializeField] private float rotationTransitionTime;

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(instance);
    }

    public void hip()
    { 
        if ((Player.instance.currentState & (Player.WeaponState.Running | Player.WeaponState.AimDownSight|Player.WeaponState.Reload|Player.WeaponState.Shooting|Player.WeaponState.Holster)) != 0)
        {
            GameObject weapon = Weapon.instance.Mesh;
            DG.Tweening.Sequence dgSequence = DOTween.Sequence();
            dgSequence.Join(weapon.transform.DOMove(HipCamTransform.position, positionTransitionTime))
            .Join(weapon.transform.DORotateQuaternion(HipWeaponTransform.rotation, rotationTransitionTime))
            .SetEase(Ease.InSine);
            Player.instance.enableState(Player.WeaponState.Hip);
        }
        else Debug.Log("Cant Hipfire");
    }
}
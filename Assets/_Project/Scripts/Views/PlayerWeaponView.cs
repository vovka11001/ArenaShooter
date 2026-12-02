using UnityEngine;

public class PlayerWeaponView : MonoBehaviour
{
    [SerializeField] private GameObject _rangedModel;
    [SerializeField] private GameObject _meleeModel;

    public void Show(WeaponType weapon)
    {
        _rangedModel.SetActive(weapon == WeaponType.Ranged);
        _meleeModel.SetActive(weapon == WeaponType.Melee);
    }
}
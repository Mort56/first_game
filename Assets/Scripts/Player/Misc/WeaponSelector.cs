using System;
using UnityEngine;

public class WeaponSelector : MonoBehaviour
{
    [SerializeField] private WeaponDatabase weaponDatabase;
    [SerializeField] private WeaponType weaponType;
    [SerializeField] private AbstractInteractable interactableObject;


    private void OnEnable()
    {
        AbstractInteractable.onPlayerInteract += AbstractInteractable_onPlayerInteract; ;
    }

    private void AbstractInteractable_onPlayerInteract(InteractableObjectEventArgs e)
    {
        if (e.type == TypeOfInteractableObject.WeaponStand && e.interactableObject == interactableObject)
        {
            Weapon weapon = weaponDatabase.GetWeaponById((int)weaponType);
            GameManager.Initial(weapon);
        }
    }

    private void OnDisable()
    {
        AbstractInteractable.onPlayerInteract -= AbstractInteractable_onPlayerInteract;
    }
}

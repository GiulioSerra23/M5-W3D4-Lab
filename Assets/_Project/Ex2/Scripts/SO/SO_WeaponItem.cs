using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon Item", menuName = "Data/Items/Weapon Item")]
public class SO_WeaponItem : SO_GenericItem
{
    [SerializeField] private int _damage;

    public int Damage => _damage;

    public override void Use(GameObject user, GameObject target)
    {
        Debug.Log($"{target.name} use {Name} and attack for {_damage} damage");
    }
}

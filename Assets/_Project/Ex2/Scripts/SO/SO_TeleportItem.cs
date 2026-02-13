using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Teleport Item", menuName = "Data/Items/Teleport Item")]
public class SO_TeleportItem : SO_GenericItem
{
    [SerializeField] private float _castTime = 3f;

    public override void Use(GameObject user, GameObject target)
    {
        Action action = () =>
        {
            user.transform.position = new Vector3(0f, user.transform.position.y, 0f);
            InventoryManager.Instance.RemoveItem(this);
        };

        GameRunner.Instance.RunTimedAction(_castTime, action);
    }
}

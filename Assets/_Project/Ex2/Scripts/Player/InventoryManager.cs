using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [SerializeField] private GameObject _player;
    [SerializeField] private List<SO_GenericItem> _inventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void TryToUse(int itemIndex, GameObject target)
    {
        if (itemIndex < 0 || itemIndex >= _inventory.Count) return;
        if (_inventory[itemIndex] == null) return;

        _inventory[itemIndex].Use(_player, target);
    }

    public int FindItem(SO_GenericItem item)
    {
        for(int i = 0; i < _inventory.Count; i++)
        {
            if (_inventory[i] == item) return i;
        }
        return -1;
    }

    public bool HasItem(SO_GenericItem item)
    {
        return FindItem(item) >= 0;
    }

    public void AddItem(SO_GenericItem item)
    {
        _inventory.Add(item);
    }

    public void RemoveItem(SO_GenericItem item)
    {
        int foundIndex = FindItem(item);
        RemoveItem(foundIndex);
    }

    public void RemoveItem(int index)
    {
        if(index < 0 || index >= _inventory.Count) return;

        _inventory.RemoveAt(index);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) TryToUse(0, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) TryToUse(1, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) TryToUse(2, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha4)) TryToUse(3, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha5)) TryToUse(4, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha6)) TryToUse(5, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha7)) TryToUse(6, _player);
        else if (Input.GetKeyDown(KeyCode.Alpha8)) TryToUse(7, _player);
    }
}

using System;
using UnityEngine;

public class Item_Remove : Item
{
    public void Awake()
    {
        _itemType = ItemType.Remove;
        _itemNum = 0;
    }

    public override void OnUse()
    {
        
    }
}

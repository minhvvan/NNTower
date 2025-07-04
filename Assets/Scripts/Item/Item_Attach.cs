using System;
using UnityEngine;

public class Item_Attach : Item
{
    public void Awake()
    {
        _itemType = ItemType.Attach;
        _itemNum = 0;
    }

    public override void OnUse()
    {
        
    }
}

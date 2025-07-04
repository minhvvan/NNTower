using System;
using UnityEngine;

public class Item_AddTime : Item
{
    public void Awake()
    {
        _itemType = ItemType.AddTime;
        _itemNum = 0;
    }

    public override void OnUse()
    {
        
    }
}

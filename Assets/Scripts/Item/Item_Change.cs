using System;
using UnityEngine;

public class Item_Change : Item
{
    public void Awake()
    {
        _itemType = ItemType.Change;
        _itemNum = 0;
    }

    public override void OnUse()
    {
        
    }
}

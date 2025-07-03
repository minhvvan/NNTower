using UnityEngine;

public abstract class Item : MonoBehaviour
{
    private ItemType _itemType  = ItemType.None;
    private int _itemNum = 0;
    
    public void Add(int amount = 1)
    {
        _itemNum += amount;
    }    
    
    public void Use()
    {
        if (_itemNum <= 0) return;
        _itemNum--;
        OnUse();
    }
    public void Clear()
    {
        _itemNum = 0;
    }
    
    public abstract void OnUse();
}

using System;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.UI;


public enum ItemType
{
    Change, Attach, AddTime, Remove , None
}
public class ItemController : MonoBehaviour
{
    [SerializeField]
    private SerializedDictionary<ItemType, Button>  ItemButtons = new ();
    
    private SerializedDictionary<ItemType, Item>  _itemDict =  new ();


    private void Awake()
    {
        foreach (var pair in ItemButtons)
        {
            var itemType = pair.Key;
            pair.Value.onClick.AddListener(() => UseItem(itemType));
        }
    }

    private void AddItem(ItemType itemType)
    {        
        if (_itemDict.TryGetValue(itemType, out var item))
        {
            item.Add();
        }
    }

    private void UseItem(ItemType itemType)
    { 
        if (_itemDict.TryGetValue(itemType, out var item))
        {
            item.Use();
        }
    }

    public void Initialize()
    {
        foreach (var pair in _itemDict)
        {
            pair.Value?.Clear();
        }
    }
}

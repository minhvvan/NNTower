using System;
using AYellowpaper.SerializedCollections;
using Managers;
using UI;
using UI.Elements;
using UnityEngine;
using Utils;


public enum ItemType
{
    Change, Attach, AddTime, Remove , None
}
public class ItemController : MonoBehaviour
{
    [SerializeField] private SerializedDictionary<ItemType, ItemButton>  ItemButtons = new ();
    [SerializeField] private SerializedDictionary<ItemType, ItemPanelUI>  ItemPanels = new ();
    [SerializeField] private ItemData itmData;

    private SerializedDictionary<ItemType, int>  _itemDict =  new ();
    
    
    private void Start()
    {
        foreach (var pair in ItemButtons)
        {
            //아이템 패널 열기로 수정
            pair.Value.OnItemButtonClicked +=  OpenItemPanel;
        }
        EventManager.Instance.AddListener(GameEvents.ItemUsed,_ =>
        {
            SetItemButtonsActive(false);
        });
        EventManager.Instance.AddListener(GameEvents.DropBtnClicked,() =>
        {
            SetItemButtonsActive(false);
        });
        EventManager.Instance.AddListener(GameEvents.NewBlockSpawned,()=>
            SetItemButtonsActive(true));
    }

    private void AddItem(ItemType itemType)
    {        
        if (_itemDict.ContainsKey(itemType))
        {
            _itemDict[itemType]++;
            SetItemNum(itemType);
        }
    }

    public void UseItem(ItemType itemType)
    { 
        if (_itemDict.ContainsKey(itemType))
        {
            if (_itemDict[itemType] > 0) _itemDict[itemType]--; 
            
            EventManager.Instance.TriggerEvent(GameEvents.ItemUsed, itemType);
            SetItemNum(itemType);
        }
    }

    private void SetItemNum(ItemType itemType)
    {
        if (ItemButtons.TryGetValue(itemType, out var button))
        {
            button.SetItemNum(_itemDict[itemType]);
        }
    }

    public int GetItemNum(ItemType itemType)
    {
        return _itemDict.ContainsKey(itemType) ? _itemDict[itemType] : 0;
    }

    public void Initialize()
    {
        foreach (var pair in itmData.itemDict)
        {
            _itemDict[pair.Key] = pair.Value;
            SetItemNum(pair.Key);
        }
    }

    public void OpenItemPanel(ItemType itemType)
    {
        ItemPanels[itemType].Show();
    }

    public void SetItemButtonsActive(bool active)
    {
        foreach (var button in ItemButtons)
        {
            button.Value.SetButtonActive(active);
        }
    }
}

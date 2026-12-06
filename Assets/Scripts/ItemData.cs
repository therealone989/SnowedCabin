using UnityEngine;

[CreateAssetMenu(fileName = "NewItem",
menuName = "Snowhere/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;

    public ItemType itemType;

    public bool stackable;
    public int maxStack = 1;
}

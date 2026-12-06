using Unity.VisualScripting;
using UnityEngine;

public class KeyItemReward : MonoBehaviour, IReward
{
    public string keyName; // the name of the key this pickup gives, typed in the Inspector
    public string description;
    private PlayerInventory inventory; // saved reference to the player's inventory

    private void Start()
    {
        inventory = FindAnyObjectByType<PlayerInventory>(); // finds the PlayerInventory in the scene and saves it
    }

    public void Reward()
    {
        if (inventory.AddKeyItem(new KeyItem(keyName, description)))// adds this key item to the player's key item list
        {
        }
    }
}

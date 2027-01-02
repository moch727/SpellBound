using System;
using UnityEngine;

public interface IInteractable
{
    void interact(PlayerScript player);
}
public class ItemScript : MonoBehaviour, IInteractable
{
    [SerializeField] String itemName; //If it matters, substitute it (i.e key)
    public GameObject item;

    public void interact(PlayerScript player)
    {
        GetComponent<ParticleSystem>().Stop();
        player.addItem(itemName, item);
        Destroy(gameObject);
    }
}

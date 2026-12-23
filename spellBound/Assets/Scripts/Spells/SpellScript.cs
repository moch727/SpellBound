using System;
using UnityEngine;
public interface ISpellBehaviour
{
    void triggerSpell(GameObject owner);
}
public class SpellScript : MonoBehaviour, IHitbox
{
    public enum SpellType
    {
        Projectile, 
        Construct, //For spells that are created, then projectiles are fired from it
        LightDependant
    }

    public GameObject[] otherProjectiles;
    public GameObject impactEffect;

    public string spellName;
    public SpellType spellType;
    public Sprite spellIcon;
    public int animID;

    public float damage;
    public int lightcost;
    public Vector3 targetPosition;

    //[HideInInspector]
    public GameObject owner;
    private String ownerTag;
    public float getDamage()
    {
        return damage;
    }

    public bool isOwner(string target)
    {
        //owner.CompareTag(target)
        return ownerTag.CompareTo(target) == 0;
    }

    public void SetOwner(GameObject owner)
    {
        this.owner = owner;
        ownerTag = owner.tag;
    }

    public void shoot()
    {
        if(GetComponent<Collider>() != null) GetComponent<Collider>().enabled = true;
        ISpellBehaviour[] spellBehaviours = GetComponents<ISpellBehaviour>();
        foreach(ISpellBehaviour i in spellBehaviours)
        {
            i.triggerSpell(owner);
        }
    }

    public void DestroySpell()
    {
        if (impactEffect != null) GameObject.Instantiate(impactEffect, transform.position, transform.rotation);
        if (spellType == SpellType.Projectile) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        //((other.gameObject.CompareTag("Enemy") && owner.CompareTag("Player")) || (other.gameObject.CompareTag("Player") && owner.CompareTag("Enemy")))
        if (other.GetComponent<EntityHealthScript>() != null && !other.CompareTag(ownerTag))
        {
            DestroySpell();
        }
        //!owner.CompareTag("Player")
        else if (ownerTag.CompareTo("Player") != 0 && other.GetComponent<ShieldScript>() != null)
        {
            Destroy(gameObject);
        }
        else if (other.gameObject.CompareTag("Terrain")  || other.CompareTag("Interactable") && !other.isTrigger)
        {
            if (spellType == SpellType.Projectile) Destroy(gameObject);

        }
    }

}

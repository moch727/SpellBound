using System.Collections;
using UnityEngine;

public class ShadowBulletSpawn : MonoBehaviour
{
    [SerializeField] GameObject bullet;
    [SerializeField] float waitTime;
    private float count;
    private SpellScript spellScript;
    void Start()
    {
        spellScript = GetComponent<SpellScript>();
        transform.parent = null;
        StartCoroutine(DelayFire());
    }

    IEnumerator DelayFire()
    {
        
        // spellObject.GetComponent<ParticleSystem>().Pause();
        while (count < waitTime)
        {
            count += Time.deltaTime;
            transform.LookAt(spellScript.owner.GetComponent<AIScript>().target.transform.position + Vector3.up, transform.up);
            // spellObject.transform.rotation = transform.rotation;
            yield return null;
        }
        GameObject spellObject = GameObject.Instantiate(bullet, transform.position, transform.rotation);
        // spellObject.GetComponent<ParticleSystem>().Play();
        spellObject.GetComponent<SpellScript>().SetOwner(gameObject);
        spellObject.GetComponent<SpellScript>().shoot();
    }
}

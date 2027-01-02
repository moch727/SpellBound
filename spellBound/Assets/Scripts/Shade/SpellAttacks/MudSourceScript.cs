using UnityEngine;

public class MudSourceScript : MonoBehaviour, ISpellBehaviour
{
    private SpellScript spellScript;
    [SerializeField] GameObject spellObject;
    [SerializeField] int castNumber;

    void Start()
    {
        spellScript = GetComponent<SpellScript>();
        transform.rotation = Quaternion.identity;
    }
    public void triggerSpell(GameObject owner)
    {
        //Fire in three directions forward, and play impact animation
        for (int i = 0; i < castNumber; i++)
        {
            GameObject newMud = GameObject.Instantiate(spellObject, transform.position, Quaternion.identity);
            SpellScript mudSS = newMud.GetComponent<SpellScript>();

            calculateTargetPosition(i, mudSS, owner.GetComponent<AIScript>());
            mudSS.SetOwner(owner);
            mudSS.shoot();
        }
        spellScript.DestroySpell();
    }

    private void calculateTargetPosition(int index, SpellScript s, AIScript owner)
    {
        Transform t = Transform.Instantiate(spellScript.owner.transform);
        t.Rotate(t.up * 45f);
        t.Rotate(t.up * -45f * index);

        Vector3 targetPosition = t.position + t.forward * Vector3.Distance(owner.transform.position, owner.target.transform.position);
        s.transform.rotation = t.rotation;
        s.targetPosition = targetPosition;
        Destroy(t.gameObject);
    }

}

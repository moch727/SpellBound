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
        for(int i = 0; i < castNumber; i++)
        {
            GameObject newMud = GameObject.Instantiate(spellObject, transform.position, transform.rotation);
            calculateTargetPosition(i, newMud.GetComponent<SpellScript>());
            newMud.GetComponent<SpellScript>().owner = owner;
            newMud.GetComponent<SpellScript>().shoot();
        }
        spellScript.DestroySpell();
    }

    private void calculateTargetPosition(int index, SpellScript s)
    {
        Transform t = Transform.Instantiate(spellScript.owner.transform);
        t.Rotate(t.up * 45f);
        t.Rotate(t.up * -45f * index);

        Vector3 targetPosition = t.position + t.forward * 5f;
        s.transform.rotation = t.rotation;
        s.targetPosition = targetPosition;
        Destroy(t.gameObject);
    }

}

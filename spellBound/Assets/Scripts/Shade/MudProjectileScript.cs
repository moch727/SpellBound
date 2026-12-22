using UnityEngine;

public class MudProjectileScript : MonoBehaviour, ISpellBehaviour
{
    private SpellScript script;
    private Rigidbody rb;

    [SerializeField] ParticleSystem ballEffect;
    [SerializeField] ParticleSystem flashEffect;
    [SerializeField] ParticleSystem splashEffect;
    void Awake()
    {
        script = GetComponent<SpellScript>();
        rb = GetComponent<Rigidbody>();
    }
    public void triggerSpell(GameObject owner)
    {
        //transform.rotation = owner.transform.rotation; //Done inside enemy combat#createSpell
        Vector3 target;
        if(script.targetPosition != Vector3.zero) target = script.targetPosition;
        else target = owner.GetComponent<AIScript>().target.transform.position;

        Vector3 targetPosition = new Vector3(target.x, 0, target.z);
        Vector3 currentPosition = new Vector3(transform.position.x, 0, transform.position.z);

        float travellTime = Mathf.Sqrt(2 * Mathf.Abs(target.y - transform.position.y) / 9.8f); //kinematics formula
        float velocity = Vector3.Distance(targetPosition, currentPosition) / travellTime;

        // transform.LookAt(targetPosition);

        rb.linearVelocity =  transform.forward * velocity; //owner.transform.forward
        transform.parent = null;
        rb.useGravity = true;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Terrain") || other.gameObject.CompareTag("Player"))
        {
            Destroy(ballEffect);
            flashEffect.gameObject.SetActive(true);
            GameObject.Instantiate(splashEffect, transform.position, Quaternion.identity);
            GetComponent<Collider>().enabled = false;
        }
    }
    // private void OnCollisionEnter(Collision collision)
    // {
    //     if (collision.gameObject.CompareTag("Terrain") || collision.gameObject.CompareTag("Player"))
    //     {
    //         Destroy(ballEffect);
    //         flashEffect.gameObject.SetActive(true);
    //         GameObject.Instantiate(splashEffect, transform.position, Quaternion.identity);
    //         GetComponent<Collider>().enabled = false;
    //     }
    // }

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Terrain"))
    //    {
    //        Destroy(ballEffect);
    //        flashEffect.gameObject.SetActive(true);
    //        GameObject.Instantiate(splashEffect, transform.position, Quaternion.identity);
    //        GetComponent<Collider>().enabled = false;
    //    }
    //}
}

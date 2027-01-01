using UnityEngine;

public class DetectionScript : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 initialPosition;

    
    [SerializeField] LayerMask layersToHit;

    public float aggroRange; //Max distance for ai aggro to be released

    //SphereColliderRadius + 3 will result in roughly the same unit distance.

    //If aggroRange is bigger than radius, aggroRange will be the distance needed to deaggro.
    //X If smaller aggroRange decides the distance for aggro, and radius will be the deaggro distance

    [SerializeField] bool enableLineOfSight;

    //[HideInInspector]
    public bool detected = false;
    public bool isVisible = false;
    public GameObject target;
    
    public SphereCollider runbackDetector; //Planned for entities with line of sight : When going back to their initial "watching area", they will have a sphere range where they can detect the player

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        // if(target != null) Debug.Log(Vector3.Distance(target.transform.position, transform.position));
        isVisible = target != null ? canBeSeen() && inLineOfSight() : false;
        // if (target != null)
        // {
        //     transform.forward = (target.transform.position + Vector3.up * 0.5f - transform.position).normalized;
        // }
        //Ignore light layer to prevent the light hitboxes from interfering

        if (target != null && Vector3.Distance(transform.position, target.transform.position) >= aggroRange) //remove vertical distance difference
        {
            // Debug.Log("Cant be found");
            detected = false;
            target = null;
        }

        if(runbackDetector != null && transform.position == initialPosition) runbackDetector.enabled = false; 
    }

    public bool IsFullyVisible()
    {
        return inLineOfSight() && canBeSeen();
    }

    private bool canBeSeen()
    {
        return Physics.Raycast(transform.position, (target.transform.position + Vector3.up * 1.5f + transform.forward * 0.5f - transform.position).normalized, out RaycastHit hit, aggroRange, layersToHit) && hit.collider.CompareTag("Player");
    }

    private bool inLineOfSight() //Is the object actually facing the target?
    {
        if (enableLineOfSight)
        {
            Quaternion r = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation((target.transform.position - transform.position).normalized), 360f);
            return Mathf.Abs(transform.rotation.eulerAngles.y - r.eulerAngles.y) < 90;
        }
        return true;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            //Player has entered visible range
            detected = true;
            target = other.gameObject;
        }
    }
}

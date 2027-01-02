using Unity.VisualScripting;
using UnityEngine;

public class TutorialCheckpoint : MonoBehaviour
{
    [SerializeField] TutorialTextScript observer;
    [SerializeField] int index;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            observer.switchText(index);
            observer.fadeText(1);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            observer.fadeText(0);
        }
    }
}

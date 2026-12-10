
using UnityEngine;
using System.Collections;

public class ObjectVisibility : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string objectBTag;
    [SerializeField] private GameObject objectToToggle;

    [Header("Cooldown")]
    [SerializeField] private float disappearDelay = 0.5f;

    private Coroutine disappearCoroutine;

    private void Start()
    {
        objectToToggle.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(objectBTag))
        {
            // Cancel pending disappearance
            if (disappearCoroutine != null)
            {
                StopCoroutine(disappearCoroutine);
                disappearCoroutine = null;
            }

            // Show the object
            objectToToggle.SetActive(true);

            Debug.Log("AI entered Object B trigger!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(objectBTag))
        {
            // Start disappearance cooldown
            if (disappearCoroutine != null)
            {
                StopCoroutine(disappearCoroutine);
            }

            disappearCoroutine = StartCoroutine(DisappearAfterDelay());

            Debug.Log("AI exited Object B trigger!");
        }
    }

    private IEnumerator DisappearAfterDelay()
    {
        yield return new WaitForSeconds(disappearDelay);

        objectToToggle.SetActive(false);

        disappearCoroutine = null;
    }
}

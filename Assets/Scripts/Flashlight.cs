using UnityEngine;

public class Flashlight : MonoBehaviour, IInteractable
{
    private string interactText = "Get Flashlight";

    public GameObject lightSource;
    public MeshCollider meshCollider;

    private bool collectedFlashlight = false;

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.F) && collectedFlashlight)
        {
            lightSource.SetActive(!lightSource.activeInHierarchy);
            GameManager.Instance.flashlightOn = lightSource.activeSelf;
        }
    }

    public void Interact()
    {
        if (!collectedFlashlight)
        {
            CollectFlashlight();
        }
    }

    public string GetInteractText()
    {
        return interactText;
    }


    public void CollectFlashlight()
    {
        GameManager.Instance.hasFlashlight = true;
        collectedFlashlight = true;

        Transform camera = Camera.main.transform;

        meshCollider.enabled = false;

        transform.parent = camera;
        transform.forward = camera.forward;
        transform.position = camera.position;

    }

}

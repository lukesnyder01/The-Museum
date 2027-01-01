using UnityEngine;

public class GemController : CollectibleItem
{
    public GameObject particleEffect;
    private Vector3 particleOffset = new Vector3(0, 0.7f, 0);

    void Start()
    {
        if (GameManager.Instance.collectedItems.ContainsKey(uuid))
            gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.tag == "Player")
        {
            CollectItem();
        }
    }

    public override void CollectItem()
    {
        if (uuid == 0)
        {
            Debug.Log("UUID is 0");
            return;
        }

        GameManager.Instance.CollectItem(uuid, itemName);
        Instantiate(particleEffect, transform.position + particleOffset, transform.rotation);
        Destroy(gameObject);
    }

}

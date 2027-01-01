using UnityEngine;

public abstract class CollectibleItem: MonoBehaviour
{
    public string itemName;
    public int uuid = 0;

    // Abuse this method that's called in editor
    // We're not drawing gizmos, we're just using it to assign a uuid
    public virtual void OnDrawGizmos()
    {
        AssignUUID();
    }

    public virtual void AssignUUID()
    {
        if (uuid == 0)
        {
            uuid = Random.Range(0, 1000000000);
        }
    }

    public virtual void CollectItem()
    {
        if (uuid == 0)
        {
            Debug.Log("UUID is 0");
            return;
        }

        GameManager.Instance.CollectItem(uuid, itemName);
        Destroy(gameObject);
    }


}

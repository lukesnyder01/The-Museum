using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Object/Door Database", fileName = "DoorDatabase")]
public class DoorDatabase : ScriptableObject
{
    [SerializeField] private List<DoorData> doors = new List<DoorData>();

    public DoorData GetDoor(string doorId)
    {
        if (string.IsNullOrEmpty(doorId)) return null;

        for (int i = 0; i < doors.Count; i++)
        {
            if (doors[i].doorId == doorId)
                return doors[i];
        }
        return null;
    }

    public void AddDoor(string doorId, string sceneName, Vector3 position, Quaternion rotation)
    {
        if (string.IsNullOrEmpty(doorId))
        {
            Debug.LogWarning("DoorDatabase.AddDoor: refusing to write a door with an empty ID.");
            return;
        }

        DoorData existing = GetDoor(doorId);
        if (existing != null)
        {
            existing.sceneName = sceneName;
            existing.position = position;
            existing.rotation = rotation;
            return;
        }

        doors.Add(new DoorData
        {
            doorId = doorId,
            sceneName = sceneName,
            position = position,
            rotation = rotation
        });
    }


#if UNITY_EDITOR
    /// <summary>
    /// Duplicate-ID check, run on validate. Doesn't mutate anything — just warns.
    /// </summary>
    private void OnValidate()
    {
        HashSet<string> seen = new HashSet<string>();
        for (int i = 0; i < doors.Count; i++)
        {
            string id = doors[i].doorId;
            if (string.IsNullOrEmpty(id))
            {
                Debug.LogWarning($"DoorDatabase: entry {i} has an empty doorId.", this);
                continue;
            }
            if (!seen.Add(id))
                Debug.LogWarning($"DoorDatabase: duplicate doorId '{id}'.", this);
        }
    }
#endif
}
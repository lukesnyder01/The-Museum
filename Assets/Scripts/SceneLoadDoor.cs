using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class SceneLoadDoor : MonoBehaviour, IInteractable
{
    public string doorID;
    public string targetDoorID;

    public DoorDatabase doorDatabase;

    GameManager gameManager;

    private bool hasInteractedWith = false;

    public string interactText;

    private string targetScene;

#if UNITY_EDITOR

    [ContextMenu("Sync To Door Database")]
    private void SyncToDatabase()
    {
        AddDoorData();
    }
#endif


    public void Interact()
    {
        if (!hasInteractedWith)
        {
            hasInteractedWith = true;
            SetPlayerSpawnTarget();
            AudioManager.Instance.PlayImmediate("Open Door");
            SceneFader.Instance.TransitionToScene(targetScene);
        }
    }

    public string GetInteractText()
    {
        return interactText;
    }

    private void SetPlayerSpawnTarget()
    {
        gameManager = GameManager.Instance;
        gameManager.spawnInitialized = true;
        DoorData targetDoor = doorDatabase.GetDoor(targetDoorID);
        Quaternion targetRotation = targetDoor.rotation * Quaternion.Euler(0f, 180f, 0f);
        Vector3 targetPosition = targetDoor.position + (targetRotation * Vector3.forward) + Vector3.up;
        targetScene = targetDoor.sceneName;
        gameManager.lastSpawnPos = targetPosition;
        gameManager.lastSpawnRot = targetRotation;
    }

    private void AddDoorData()
    {
        doorDatabase.AddDoor(doorID, gameObject.scene.name, transform.position, transform.rotation);
        EditorUtility.SetDirty(doorDatabase);
    }

}

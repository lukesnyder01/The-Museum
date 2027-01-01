using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    public DoorDatabase doorDatabase;

    public bool spawnInitialized;
    public Vector3 lastSpawnPos;
    public Quaternion lastSpawnRot;

    public List<Vector3> collectedGems = new List<Vector3>();
    public List<Vector3> unlockedDoors = new List<Vector3>();

    public Dictionary<int, string> collectedItems = new Dictionary<int, string>();

    public Flashlight flashlightPrefab;
    public bool hasFlashlight;
    public bool flashlightOn;

    public static GameManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
    }


    public void CollectItem(int uuid, string name)
    {
        collectedItems.Add(uuid, name);
        AudioManager.Instance.PlayImmediate("Crystal Chime");
        PersistentCanvas.Instance.gemsCollectedText.text = collectedGems.Count.ToString();
    }

    private void Initialize()
    {
        spawnInitialized = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!hasFlashlight || mode != LoadSceneMode.Single) return;

        foreach (Flashlight old in FindObjectsByType<Flashlight>(FindObjectsSortMode.None))
        {
            Destroy(old.gameObject);
        }

        Flashlight flashlight = Instantiate(flashlightPrefab);
        flashlight.CollectFlashlight();
        flashlight.lightSource.SetActive(flashlightOn);
    }
}

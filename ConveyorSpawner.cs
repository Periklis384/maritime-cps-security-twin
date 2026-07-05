using System.Collections;
using UnityEngine;

public class ConveyorSpawner : MonoBehaviour
{
    [Tooltip("Assign the complete, unpacked prefabs to spawn.")]
    public GameObject[] objectPrefabs;
    public Transform spawnPoint;
    public float spawnInterval = 2f;
    public ConveyorBelt2 conveyor;
    public ShelfGrid shelf;

    [Header("Randomization Settings")]
    [Tooltip("Πόσο αριστερά-δεξιά από το κέντρο θα βγαίνουν τα αντικείμενα")]
    public float spawnWidthRange = 0.4f; 

    private bool canSpawn = true;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (canSpawn && !shelf.IsFull())
            {
                SpawnRandomObject();
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnRandomObject()
    {
        int index = Random.Range(0, objectPrefabs.Length);

        // --- ΛΕΙΤΟΥΡΓΙΑ 1: Τυχαία θέση στον άξονα Χ ---
        float randomX = Random.Range(-spawnWidthRange, spawnWidthRange);
        Vector3 randomSpawnPos = spawnPoint.position + new Vector3(randomX, 0, 0);

        // --- ΛΕΙΤΟΥΡΓΙΑ 2: Τυχαία περιστροφή κατά το spawn ---
        Quaternion randomRot = Quaternion.Euler(0, Random.Range(0, 360), 0);

        GameObject obj = Instantiate(objectPrefabs[index], randomSpawnPos, randomRot);

        // --- ΛΕΙΤΟΥΡΓΙΑ 3: Τυχαίο χρώμα (Visual Quality Control) ---
        Renderer renderer = obj.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = new Color(Random.value, Random.value, Random.value);
        }

        // Set scale
        obj.transform.localScale = Vector3.one * 0.005f;

        // Add Collider αν λείπει
        if (!obj.GetComponent<Collider>())
        {
            obj.AddComponent<BoxCollider>();
        }

        // Add Rigidbody αν λείπει
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (!rb)
        {
            rb = obj.AddComponent<Rigidbody>();
        }

        rb.constraints = RigidbodyConstraints.FreezeRotationZ;
        rb.linearDamping = 0.2f;

        // Tag
        obj.tag = "ShelfItem";

        // Grab behavior
        if (!obj.GetComponent<ObjectGrabable>())
        {
            obj.AddComponent<ObjectGrabable>();
        }

        Debug.Log($"Spawned '{obj.name}' with 3 random features!");
    }

    public void SetCanSpawn(bool value)
    {
        canSpawn = value;
    }
}
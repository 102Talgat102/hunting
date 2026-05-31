using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WolfSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject wolfPrefab;
    public Transform centerPoint;

    [Min(1)]
    public int maxWolvesInZone = 4;

    [Min(1)]
    public int maxNightWolvesInZone = 7;

    public float spawnRadius = 25f;
    public float minDistanceBetweenWolves = 3f;
    public float minDistanceFromPlayer = 10f;

    [Header("Summon Spawn Settings")]
    public float summonMinDistanceFromWolf = 1.5f;
    public float summonMaxDistanceFromWolf = 3f;

    [Header("Respawn Time")]
    public float dayRespawnDelay = 60f;
    public float nightRespawnDelay = 20f;

    [Header("References")]
    public SimpleDayNight dayNightSystem;
    public Transform player;

    [Header("Debug")]
    public bool showDebugLogs = true;

    private readonly List<GameObject> normalWolves = new List<GameObject>();
    private readonly List<GameObject> summonedWolves = new List<GameObject>();

    private float respawnTimer = 0f;
    private bool previousIsNight = false;

    private void Start()
    {
        if (centerPoint == null)
            centerPoint = transform;

        if (dayNightSystem == null)
            dayNightSystem = FindFirstObjectByType<SimpleDayNight>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        previousIsNight = IsNightNow();
        SpawnMissingWolvesImmediately();
    }

    private void Update()
    {
        CleanupDeadReferences();

        bool isNight = IsNightNow();

        if (isNight != previousIsNight)
        {
            OnDayNightChanged(isNight);
            previousIsNight = isNight;
        }

        int currentMaxWolves = GetCurrentMaxWolves();

        if (normalWolves.Count >= currentMaxWolves)
        {
            respawnTimer = 0f;
            return;
        }

        respawnTimer += Time.deltaTime;

        float currentRespawnDelay = GetCurrentRespawnDelay();

        if (respawnTimer >= currentRespawnDelay)
        {
            respawnTimer = 0f;
            SpawnOneWolf();
        }
    }

    private bool IsNightNow()
    {
        return dayNightSystem != null && dayNightSystem.IsNight;
    }

    private int GetCurrentMaxWolves()
    {
        return IsNightNow() ? maxNightWolvesInZone : maxWolvesInZone;
    }

    private float GetCurrentRespawnDelay()
    {
        return IsNightNow() ? nightRespawnDelay : dayRespawnDelay;
    }

    private void OnDayNightChanged(bool isNight)
    {
        CleanupDeadReferences();

        if (isNight)
        {
            if (showDebugLogs)
                Debug.Log("WolfSpawner: наступила ночь, теперь действует ночной лимит волков.");

            SpawnMissingWolvesImmediately();
        }
        else
        {
            if (showDebugLogs)
                Debug.Log("WolfSpawner: наступил день, лишние обычные волки будут удалены до дневного лимита.");

            ReduceToDayLimit();
        }

        respawnTimer = 0f;
    }

    private void CleanupDeadReferences()
    {
        for (int i = normalWolves.Count - 1; i >= 0; i--)
        {
            if (normalWolves[i] == null)
                normalWolves.RemoveAt(i);
        }

        for (int i = summonedWolves.Count - 1; i >= 0; i--)
        {
            if (summonedWolves[i] == null)
                summonedWolves.RemoveAt(i);
        }
    }

    private void SpawnMissingWolvesImmediately()
    {
        CleanupDeadReferences();

        int currentMaxWolves = GetCurrentMaxWolves();
        int missingCount = currentMaxWolves - normalWolves.Count;

        for (int i = 0; i < missingCount; i++)
        {
            SpawnOneWolf();
        }
    }

    private void ReduceToDayLimit()
    {
        CleanupDeadReferences();

        while (normalWolves.Count > maxWolvesInZone)
        {
            GameObject wolfToRemove = normalWolves[normalWolves.Count - 1];
            normalWolves.RemoveAt(normalWolves.Count - 1);

            if (wolfToRemove != null)
                Destroy(wolfToRemove);
        }
    }

    private void SpawnOneWolf()
    {
        if (wolfPrefab == null)
        {
            Debug.LogWarning("WolfSpawner: wolfPrefab не назначен.");
            return;
        }

        if (centerPoint == null)
        {
            Debug.LogWarning("WolfSpawner: centerPoint не назначен.");
            return;
        }

        const int maxAttempts = 25;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 randomPoint = centerPoint.position + new Vector3(
                Random.Range(-spawnRadius, spawnRadius),
                0f,
                Random.Range(-spawnRadius, spawnRadius)
            );

            if (TrySpawnAtPosition(randomPoint, false, false))
                return;
        }

        Debug.LogWarning("WolfSpawner: не удалось найти точку для обычного спавна волка.");
    }

    public bool TrySpawnWolfNear(Vector3 wolfPosition, float nearRadius = 3f)
    {
        CleanupDeadReferences();

        const int maxAttempts = 20;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            if (dir == Vector2.zero)
                dir = Vector2.right;

            float maxDist = Mathf.Min(nearRadius, summonMaxDistanceFromWolf);

            if (maxDist <= summonMinDistanceFromWolf)
                maxDist = summonMinDistanceFromWolf + 0.1f;

            float dist = Random.Range(summonMinDistanceFromWolf, maxDist);
            Vector3 randomPoint = wolfPosition + new Vector3(dir.x * dist, 0f, dir.y * dist);

            if (TrySpawnAtPosition(randomPoint, true, true))
                return true;
        }

        if (showDebugLogs)
            Debug.Log("WolfSpawner: не удалось призвать волка рядом с воющим волком.");

        return false;
    }

    private bool TrySpawnAtPosition(Vector3 rawPosition, bool summonedWolf, bool ignorePlayerDistance)
    {
        if (!NavMesh.SamplePosition(rawPosition, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            return false;

        if (!summonedWolf && !ignorePlayerDistance && player != null)
        {
            float playerDistance = Vector3.Distance(hit.position, player.position);
            if (playerDistance < minDistanceFromPlayer)
                return false;
        }

        foreach (GameObject wolf in normalWolves)
        {
            if (wolf == null) continue;

            float distance = Vector3.Distance(hit.position, wolf.transform.position);
            if (distance < minDistanceBetweenWolves)
                return false;
        }

        foreach (GameObject wolf in summonedWolves)
        {
            if (wolf == null) continue;

            float distance = Vector3.Distance(hit.position, wolf.transform.position);
            if (distance < minDistanceBetweenWolves)
                return false;
        }

        GameObject newWolf = Instantiate(wolfPrefab, hit.position, Quaternion.identity);

        if (summonedWolf)
            summonedWolves.Add(newWolf);
        else
            normalWolves.Add(newWolf);

        WolfAI ai = newWolf.GetComponent<WolfAI>();
        if (ai != null)
        {
            ai.canSummon = !summonedWolf;
        }

        if (showDebugLogs)
        {
            Debug.Log(summonedWolf
                ? "WolfSpawner: призванный волк появился рядом."
                : "WolfSpawner: обычный волк заспавнен.");
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Transform point = centerPoint != null ? centerPoint : transform;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(point.position, spawnRadius);

        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position, minDistanceFromPlayer);
        }
    }
}
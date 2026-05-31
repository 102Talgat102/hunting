using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class DeerZoneSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnZone
    {
        public string zoneName;

        [Tooltip("Центр зоны")]
        public Transform centerPoint;

        [Range(10f, 300f)]
        public float radius = 80f;

        [Range(1, 10)]
        public int maxDeerInZone = 2;

        [HideInInspector] public List<GameObject> spawnedDeer = new List<GameObject>();
        [HideInInspector] public float respawnTimer = 0f;
    }

    [Header("References")]
    [SerializeField] private GameObject deerPrefab;
    [SerializeField] private Transform player;

    [Header("Zones")]
    [SerializeField] private SpawnZone[] zones = new SpawnZone[2];

    [Header("Spawn Settings")]
    [SerializeField] private float minDistanceFromPlayer = 40f;
    [SerializeField] private float minDistanceBetweenDeer = 18f;
    [SerializeField] private float checkInterval = 5f;
    [SerializeField] private float respawnDelay = 25f;
    [SerializeField] private int maxSpawnAttempts = 30;

    private float checkTimer;

    private void Start()
    {
        if (zones == null || zones.Length == 0)
            return;

        for (int i = 0; i < zones.Length; i++)
        {
            SpawnZone zone = zones[i];
            if (zone == null || zone.centerPoint == null) continue;

            for (int j = 0; j < zone.maxDeerInZone; j++)
            {
                TrySpawnDeerInZone(zone);
            }

            zone.respawnTimer = respawnDelay;
        }
    }

    private void Update()
    {
        checkTimer -= Time.deltaTime;

        if (checkTimer > 0f) return;
        checkTimer = checkInterval;

        if (zones == null || zones.Length == 0) return;

        for (int i = 0; i < zones.Length; i++)
        {
            SpawnZone zone = zones[i];
            if (zone == null || zone.centerPoint == null) continue;

            CleanupZone(zone);

            if (zone.spawnedDeer.Count < zone.maxDeerInZone)
            {
                zone.respawnTimer -= checkInterval;

                if (zone.respawnTimer <= 0f)
                {
                    bool spawned = TrySpawnDeerInZone(zone);

                    if (spawned)
                        zone.respawnTimer = respawnDelay;
                }
            }
            else
            {
                zone.respawnTimer = respawnDelay;
            }
        }
    }

    private void CleanupZone(SpawnZone zone)
    {
        for (int i = zone.spawnedDeer.Count - 1; i >= 0; i--)
        {
            if (zone.spawnedDeer[i] == null)
            {
                zone.spawnedDeer.RemoveAt(i);
            }
        }
    }

    private bool TrySpawnDeerInZone(SpawnZone zone)
    {
        if (deerPrefab == null || zone.centerPoint == null)
            return false;

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * zone.radius;
            Vector3 randomPoint = zone.centerPoint.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

            if (player != null && Vector3.Distance(randomPoint, player.position) < minDistanceFromPlayer)
                continue;

            if (!NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 20f, NavMesh.AllAreas))
                continue;

            if (IsTooCloseToAnyDeer(hit.position))
                continue;

            GameObject deer = Instantiate(
                deerPrefab,
                hit.position,
                Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)
            );

            DeerAI deerAI = deer.GetComponent<DeerAI>();
            if (deerAI != null)
            {
                deerAI.player = player;
            }

            zone.spawnedDeer.Add(deer);
            return true;
        }

        return false;
    }

    private bool IsTooCloseToAnyDeer(Vector3 position)
    {
        if (zones == null) return false;

        for (int i = 0; i < zones.Length; i++)
        {
            SpawnZone zone = zones[i];
            if (zone == null) continue;

            for (int j = 0; j < zone.spawnedDeer.Count; j++)
            {
                GameObject deer = zone.spawnedDeer[j];
                if (deer == null) continue;

                if (Vector3.Distance(position, deer.transform.position) < minDistanceBetweenDeer)
                    return true;
            }
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (zones == null) return;

        Gizmos.color = Color.cyan;

        for (int i = 0; i < zones.Length; i++)
        {
            SpawnZone zone = zones[i];
            if (zone == null || zone.centerPoint == null) continue;

            Gizmos.DrawWireSphere(zone.centerPoint.position, Mathf.Max(1f, zone.radius));
        }
    }
}
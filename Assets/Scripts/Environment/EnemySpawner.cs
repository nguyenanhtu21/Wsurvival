using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Day Enemies")]
    public GameObject[] dayEnemies;
    public int maxDayEnemies = 5;

    [Header("Night Enemies")]
    public GameObject[] nightEnemies;
    public int maxNightEnemies = 10;

    [Header("Spawn Interval")]
    public float checkInterval = 5f;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private float timer;
    private bool isNight;

    void Start()
    {
        isNight = DayNightCycleManager.Instance.isNight;
    }

    void Update()
    {
        CheckDayNightChange();

        timer += Time.deltaTime;
        if (timer >= checkInterval)
        {
            timer = 0;
            HandleSpawn();
        }

        activeEnemies.RemoveAll(e => e == null);
    }

    void CheckDayNightChange()
    {
        bool nowNight = DayNightCycleManager.Instance.isNight;

        if (nowNight != isNight)
        {
            isNight = nowNight;

            foreach (var e in activeEnemies)
            {
                if (e != null) Destroy(e);
            }
            activeEnemies.Clear();
        }
    }

    void HandleSpawn()
    {
        if (!isNight)
        {
            // Ban ngày
            if (activeEnemies.Count < maxDayEnemies)
                SpawnEnemy(dayEnemies);
        }
        else
        {
            // Ban đêm
            if (activeEnemies.Count < maxNightEnemies)
                SpawnEnemy(nightEnemies);
        }
    }

    void SpawnEnemy(GameObject[] enemyList)
    {
        if (enemyList.Length == 0) return;

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject prefab = enemyList[Random.Range(0, enemyList.Length)];

        GameObject enemy = Instantiate(prefab, point.position, Quaternion.identity);
        activeEnemies.Add(enemy);
    }
}

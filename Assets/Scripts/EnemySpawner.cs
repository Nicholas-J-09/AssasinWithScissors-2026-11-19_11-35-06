using System;
using System.Linq.Expressions;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    private static bool canSpawn; // only spawn if the flag is true.
    public static int level = 0;
    //----------PUBLIC VARS-----------
    public GameObject p_enemyPrefab;

    //----------PRIVATE VARS------------
    private float m_cooldown = 10;
    private GameObject[] m_enemies;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        //decrease TImer
        m_cooldown -= Time.deltaTime;

        if(m_cooldown <= 0)
        {
            m_enemies = GameObject.FindGameObjectsWithTag("Enemy");
            int count = m_enemies.Length;

            if(count == 0)
            {
                canSpawn = true;
            }

            if(count < (10 + level) && canSpawn)
            {
                SpawnEnemy(1);
                m_cooldown = 1;
            }

            if (count == (10 + level))
                canSpawn = false;
        }

    }

    void SpawnEnemy(float difficultyScale)
    {
        GameObject newEnemy = Instantiate(p_enemyPrefab);
        newEnemy.transform.position = transform.position;
        

    }
}

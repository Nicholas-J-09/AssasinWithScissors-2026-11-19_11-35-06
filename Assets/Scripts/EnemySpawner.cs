using System;
using System.Linq.Expressions;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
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

            if(count < 10)
            {
                SpawnEnemy(1);
                m_cooldown = 3;
            }

        }
    }

    void SpawnEnemy(float difficultyScale)
    {
        GameObject newEnemy = Instantiate(p_enemyPrefab);
        newEnemy.transform.position = transform.position;
        

    }
}

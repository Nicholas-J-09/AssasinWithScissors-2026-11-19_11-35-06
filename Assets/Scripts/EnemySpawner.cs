using System;
using System.Linq.Expressions;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // ----- audio ------

    public AudioManager p_audio;
    private bool canSpawn; // only spawn if the flag is true.
    public  int level = 0;
    //----------PUBLIC VARS-----------
    public GameObject p_enemyPrefab;
    public Upgrades p_upgradeMenu;
    //----------PRIVATE VARS------------
    private  float m_cooldown = 1;
    private GameObject[] m_enemies;

    private bool m_isMenuActivated = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        //decrease TImer
        m_cooldown -= Time.deltaTime;

        m_enemies = GameObject.FindGameObjectsWithTag("Enemy");
        int count = m_enemies.Length;


        if (count == 0 && m_isMenuActivated)
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();


            Upgrades menu = Instantiate(p_upgradeMenu, canvas.transform);
      
            menu.transform.position = transform.position + new Vector3(400, 200, 0);

            m_isMenuActivated = false;
        }

        if (m_cooldown <= 0)
        {

            if (count == 0 && m_cooldown != 0)
            {
                m_isMenuActivated = true;
                canSpawn = true;
                level += 1;
                m_cooldown = 10;
            }
        }
        if (count < (10 + level) && canSpawn)
        {
            SpawnEnemy(1);
        }

        if (count == (10 + level))
            canSpawn = false;


    }

    void SpawnEnemy(float difficultyScale)
    {
        GameObject newEnemy = Instantiate(p_enemyPrefab);
        newEnemy.transform.position = transform.position;

        //pass audio into the enemy instance
        Enemy enemy = newEnemy.GetComponent<Enemy>();

    }
}

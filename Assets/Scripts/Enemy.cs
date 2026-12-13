using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

public class Enemy : MonoBehaviour
{
    //----------PUBLIC VARS-----------

    public GameObject p_chiPrefab;
    public GameObject p_projectilePrefab;
    //--ENEMY AI---
    private NavMeshAgent m_agent;
    public bool m_isRanger = false;
    private Vector3 m_destination;
    //----------PRIVATE VARS-----------
    // ----- audio ----
    AudioManager m_audio;


    //--ENEMY AI-----
    private GameObject m_player;

    private Rigidbody m_rigidbody;

    //health
    private int m_maxHealth = 0;
    private int m_currentHealth = 3;

    //-------attacks-----
    public float m_hitCooldown = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
        m_maxHealth = Random.Range(6, 12);
        m_currentHealth = m_maxHealth;
        m_agent = GetComponent<NavMeshAgent>();
        m_audio = FindAnyObjectByType<AudioManager>();

        //set player variable for enemy to follow
        m_player = GameObject.FindGameObjectsWithTag("Player")[0];

        //decide whether to throw projectule or to mellee attack
        int isRanger = Random.Range(0, 10);

        //20% cahnce that an enemy will spawn a ranger
        if (isRanger > 8)
        {
            m_isRanger = true;

            //set destination
            m_destination = m_player.transform.position + new Vector3(Random.Range(-5, 5), Random.Range(-5, 5), 0.0f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(m_hitCooldown > 0)
        {   
            m_hitCooldown -= Time.deltaTime;
        }
        else if(m_isRanger && m_hitCooldown <= 0)
        {
            //shoot projectile
            GameObject proj = Instantiate(p_projectilePrefab);
            proj.transform.position = transform.position + new Vector3(0, 3.5f, 0);

            Vector3 diff = m_player.transform.position - transform.position;
            diff.y = 0;

            proj.GetComponent<Rigidbody>().AddForce((diff.normalized ) * 10 + new Vector3(0, diff.magnitude * 0.01f, 0), ForceMode.Impulse);
            m_hitCooldown = 3;
            Debug.Log("shoot");
        }

        if (!m_isRanger )
            m_destination = m_player.transform.position;

        m_agent.SetDestination(m_destination);
    }

    //-----------PUBLIC FUNCTIONS-------------
    public void TakeDamage(int damage, Vector3 knockback, float multiplier)
    {
        m_currentHealth -= damage;
        m_rigidbody.AddForce(knockback * multiplier, ForceMode.Impulse);

        //check if dead using function
        checkIfDead();
    }

    //------------PRIVATE FUNCTIONS-----------

    //CHECK IF THE ENEMY IS DEAD.
    void checkIfDead()
    {
        if(m_currentHealth <= 0)
        {

            death();
        }
    }

    //COLLISION CHECK

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player") && m_hitCooldown <= 0)
        {
            Player player = collision.gameObject.GetComponent<Player>();
            //deal damage to player
            player.takeDamage(Random.Range(3, 6), (player.transform.forward * -1).normalized, 120);

            //do animation

            //reset cooldown
            m_hitCooldown = 3;

        }
    }
    //----------getters and setters------------

    public int getHealth()
    {
        return m_currentHealth;
    }

    private void death()
    {
        if(Random.Range(0,2) < 1)
        {
            m_audio.playSFX(m_audio.grunt);

            GameObject chi = Instantiate(p_chiPrefab);
            chi.transform.position = transform.position;

        }
        Destroy(gameObject);
    }



}


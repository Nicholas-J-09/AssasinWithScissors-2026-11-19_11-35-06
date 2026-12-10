using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    //----------PUBLIC VARS-----------

    public GameObject p_chiPrefab;
    //--ENEMY AI---
    private NavMeshAgent m_agent;
    //----------PRIVATE VARS-----------

    //--ENEMY AI-----
    private GameObject m_player;

    private Rigidbody m_rigidbody;

    //health
    private int m_maxHealth = 3;
    private int m_currentHealth = 3;

    //-------attacks-----
    public float m_hitCooldown = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
        m_currentHealth = m_maxHealth;
        m_agent = GetComponent<NavMeshAgent>();

        //set player variable for enemy to follow
        m_player = GameObject.FindGameObjectsWithTag("Player")[0];
    }

    // Update is called once per frame
    void Update()
    {
        if(m_hitCooldown > 0)
        {   
            m_hitCooldown -= Time.deltaTime;
        }

        m_agent.SetDestination(m_player.transform.position);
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
            player.takeDamage(1, (player.transform.forward * -1).normalized, 120);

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
            GameObject chi = Instantiate(p_chiPrefab);
            chi.transform.position = transform.position;
        }
        Destroy(gameObject);
    }
}

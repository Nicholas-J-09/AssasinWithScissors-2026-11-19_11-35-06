using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

public class Enemy : MonoBehaviour
{
    //------------PREFABS ----------------

    //Chi for spawning Chi in when enemy dies
    public GameObject p_chiPrefab;

    //projectile for the ranger AI varient.
    public GameObject p_projectilePrefab;

    //-------------ENEMY AI----------------
    // enemy AI functions
    private NavMeshAgent m_agent;
    
    //determines attack and moving behaviour in update loop
    private bool m_isRanger = false;

    //the destination the AI moves towards
    private Vector3 m_destination;

    private GameObject m_player;

    //cooldown for hitting an enemy (or throwing projectiles.) time decrements in update()
    private float m_hitCooldown = 3.0f;


    // -------------- audio ----------------
    AudioManager m_audio;

    private Rigidbody m_rigidbody;



    //------------- HEALTH ---------------
    public int p_maxHealth = 0; // initially 0, however set to random value in start()
    public int p_currentHealth = 3; // set to max health in start();




    //-------------------- FUNCTIONS --------------------

    void Start()
    {
        //set initial values
        m_rigidbody = GetComponent<Rigidbody>();

        m_agent = GetComponent<NavMeshAgent>();
        m_audio = FindAnyObjectByType<AudioManager>();

        p_maxHealth = Random.Range(6, 12);
        p_currentHealth = p_maxHealth;

        m_player = GameObject.FindGameObjectsWithTag("Player")[0];

        //decide whether to throw projectule or to mellee attack
        int isRanger = Random.Range(0, 10);

        //20% cahnce that an enemy will spawn a ranger
        if (isRanger > 8)
        {
            m_isRanger = true;
            //set destination, within 5 units radius of player
            m_destination = m_player.transform.position + new Vector3(Random.Range(-5, 5),
                                                                      Random.Range(-5, 5),
                                                                      0.0f);
        }
    }

    void Update()   
    {
        if(m_hitCooldown > 0)
        {   
            //decrement cooldown
            m_hitCooldown -= Time.deltaTime;
        }
        //if enemy is of ranger varient and can attack
        else if(m_isRanger && m_hitCooldown <= 0)
        {
            //shoot projectile
            GameObject proj = Instantiate(p_projectilePrefab);
            proj.transform.position = transform.position + new Vector3(0, 3.5f, 0);

            //get differnece between player and enemy pos
            Vector3 diff = m_player.transform.position - transform.position;
            diff.y = 0;

            //apply physics force to projectile object. scale y value for scuffed aiming
            proj.GetComponent<Rigidbody>().AddForce((diff.normalized ) * 10
                                                        + new Vector3(0, diff.magnitude * 0.01f, 0)
                                                    , ForceMode.Impulse);

            m_hitCooldown = 3;
        }

        //update destination for non ranger enemy
        if (!m_isRanger )
            m_destination = m_player.transform.position;

        //move towards destination
        m_agent.SetDestination(m_destination);
    }

    //-----------PUBLIC FUNCTIONS-------------
    public void TakeDamage(int damage, Vector3 knockback, float multiplier)
    {
        p_currentHealth -= damage;
        m_rigidbody.AddForce(knockback * multiplier, ForceMode.Impulse);

        //check if dead using function
        checkIfDead();
    }

    //------------PRIVATE FUNCTIONS-----------

    //CHECK IF THE ENEMY IS DEAD.
    void checkIfDead()
    {
        if(p_currentHealth <= 0)
        {
            //chance of spawning Chi uppon dying
            if (Random.Range(0, 2) < 1)
            {
                GameObject chi = Instantiate(p_chiPrefab);
                chi.transform.position = transform.position;
            }

            //play sound
            m_audio.playSFX(m_audio.grunt);

            //destroy enemy object
            Destroy(gameObject);
        }
    }

    //---------------COLLISION CHECK--------------------

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player") && m_hitCooldown <= 0)
        {
            Player player = collision.gameObject.GetComponent<Player>();

            // the differnece between player and enemy, direction of knockback;
            Vector3 knockback = (player.transform.position - transform.position).normalized;

            //deal damage to player
            player.takeDamage(Random.Range(3, 6), knockback, 120);

            //reset cooldown
            m_hitCooldown = 3;

        }
    }
    //----------getters and setters------------

    public int getHealth()
    {
        return p_currentHealth;
    }





}


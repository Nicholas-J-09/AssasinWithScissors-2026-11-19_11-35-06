using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class Player : MonoBehaviour
{

    //--------------PUBLIC VARS--------------

    //------audio-------

    public AudioManager p_audioManager;

    //-----prefabs------
    public GameObject p_scissors;

    //------input------
    public InputActionReference p_movement;

    public InputActionReference p_summonScissors;

    //------health systems-----
    public int p_maxHealthPoints = 100;
    public int p_healthPoints = 100;

    public Slider healthBar;
    public Slider chiBar;

    //dont have max for chiPoints so that oyu can "Overload" your chi
    public float p_chiPoints = 100.0f;
    //--------movement----------


    //--------------PRIVATE VARS--------------

    //----components---
    //private Rigidbody m_rigidbody;

    //-----movement-----
    private CharacterController m_characterController;
    private float m_speed = 5.0f;
    private Vector3 m_movement;

    private float m_hasSummonedScissors;
    private bool m_isScissorActive = false;

    private int m_scissorDamage = 1;
    private GameObject m_scissors;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //m_rigidbody = GetComponent<Rigidbody>();
        m_characterController = GetComponent<CharacterController>();
    }


    // Update is called once per frame
    void Update()
    {
        //set rotation
        transform.forward = m_movement;
        m_movement = p_movement.action.ReadValue<Vector3>();
        //1 is true 0 is false
        m_hasSummonedScissors = p_summonScissors.action.ReadValue<float>();


        m_characterController.SimpleMove(m_movement * m_speed);

        if(m_hasSummonedScissors == 1.0f && p_chiPoints > 0.0f)
        {
            p_chiPoints -= 0.05f;
            chiBar.value = p_chiPoints / 100.0f;
        }

        if (m_hasSummonedScissors == 1.0f && !m_isScissorActive && p_chiPoints > 0.0f)
        {
            //instantiate scissor object, should exist for as long as button is pressed
            m_scissors = Instantiate(p_scissors);
            m_scissors.transform.position = transform.position;
            Scissors scissors = m_scissors.GetComponent<Scissors>();
            scissors.setDamage(m_scissorDamage);

            p_audioManager.playSFX(p_audioManager.summonScissors);

            m_isScissorActive = true;
        }
        if (m_hasSummonedScissors == 0.0f || p_chiPoints < 0.0f)
        {
            //destroy scissors
            Destroy(m_scissors);
            m_isScissorActive = false;
        }    

        //update health bars
        healthBar.value = (float)p_healthPoints / 100;
        chiBar.value = p_chiPoints / 100.0f;

    }

    private void ReturnScissors()
    {
       // m_scissors = GetComponent<Scissors>();

       // m_scissors.

    }

    private void FixedUpdate()
    {

        //transform.position += m_movement * 5.0f; //AddForce(m_movement * 10.0f, ForceMode.Force);
    }


    //---------PUBLIC FUNCTIONS------------

    public void takeDamage(int damage, Vector3 knockback, float knockbackForce)
    {
        p_healthPoints -= damage;
        m_characterController.Move(knockback * knockbackForce * Time.deltaTime);

        Debug.Log(p_healthPoints);

        if (p_healthPoints <= 0)
        {

            ChangeScene.MoveToScene(1); // moves to main menu
        }
    }


    private void OnCollisionEnter(Collision collision)
    {
        
        if(collision.gameObject.CompareTag("projectile"))
        {
            p_healthPoints -= 5;
            Destroy(collision.gameObject);
        }
    }

    public void setChi(float value)
    {
        p_chiPoints = value;
    }

    public float getChi()
    {
        return p_chiPoints;
    }

    //get and set health
    public void setMaxHealth(int value)
    {
        p_maxHealthPoints = value;
    }
    public int getMaxHealth()
    {
        return p_maxHealthPoints;
    }

    public void setHealth(int value)
    {
        p_healthPoints = value;
    }
    public int getHealth()
    {
        return p_healthPoints;
    }

    public void setSpeed(float value)
    {
        m_speed = value;
    }
    public float getSpeed()
    {
        return m_speed;
    }    

    //scissor damage - set the scissor damage output when creating instance of scissors

    //getter and setter
    public void setScissorDamage(int value)
    {
        m_scissorDamage = value;
    }

    public int getScissorDamage()
    {
        return m_scissorDamage;
    }
}

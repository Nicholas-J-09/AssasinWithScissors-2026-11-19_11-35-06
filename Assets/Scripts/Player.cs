using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class Player : MonoBehaviour
{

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

    //-------Chi Systems ---------
    //dont have max for chiPoints so that oyu can "Overload" your chi
    public float p_chiPoints = 100.0f;
    public Slider chiBar;


    //-----movement-----
    public float p_speed = 5.0f;

    private CharacterController m_characterController;
    private Vector3 m_movementInput;

    //-------scissors-----------
    
    //gets input - either 0 or 1 - from shift button.
    private float m_scissorInput;

    //flag to see if scissors are currentlya in the scene already
    private bool m_isScissorActive = false;
    public int p_scissorDamage = 1; 
    private GameObject m_scissors;



    void Start()
    {
        m_characterController = GetComponent<CharacterController>();
    }


    // Update is called once per frame
    void Update()
    {
        //set rotation - so that the player looks in the right direction
        transform.forward = m_movementInput;

        //get movememnt vector from input
        m_movementInput = p_movement.action.ReadValue<Vector3>();
        m_characterController.SimpleMove(m_movementInput * p_speed);

        //1 is true 0 is false
        m_scissorInput = p_summonScissors.action.ReadValue<float>();


        //if scissors are currently in use and player has Chi, decrememnt ChiPoints
        if(m_scissorInput == 1.0f && p_chiPoints > 0.0f)
        {
            p_chiPoints -= 5.0f * Time.deltaTime;
            chiBar.value = p_chiPoints / 100.0f;
        }

        //if the player is pressing shift and scissors arent out yet - and has chi points
        if (m_scissorInput == 1.0f && !m_isScissorActive && p_chiPoints > 0.0f)
        {
            //instantiate scissor object, should exist for as long as button is pressed
            m_scissors = Instantiate(p_scissors);
            m_scissors.transform.position = transform.position;
            Scissors scissors = m_scissors.GetComponent<Scissors>();
            scissors.setDamage(p_scissorDamage);

            p_audioManager.playSFX(p_audioManager.summonScissors);

            //set is scissors active flag to true, to ensure the player cant have more than one scissors out at a time.
            m_isScissorActive = true;
        }

        //if shift not pressed or chi-points is run out then get rid of scissors
        if (m_scissorInput == 0.0f || p_chiPoints < 0.0f)
        {
            //destroy scissors
            Destroy(m_scissors);
            m_isScissorActive = false;
        }    

        //update health bars
        healthBar.value = (float)p_healthPoints / 100;
        chiBar.value = p_chiPoints / 100.0f;

    }


    //---------PUBLIC FUNCTIONS------------

    public void takeDamage(int damage, Vector3 knockback, float knockbackForce)
    {
        p_healthPoints -= damage;
        m_characterController.Move(knockback * knockbackForce * Time.deltaTime);

        //upon death change scene to main menu
        if (p_healthPoints <= 0)
        {
            ChangeScene.MoveToScene(0); // moves to main menu
        }
    }

    //------------COLLISION --------------

    private void OnCollisionEnter(Collision collision)
    {
        //if player collides with a projectile, do set amount of damage.
        if(collision.gameObject.CompareTag("projectile"))
        {
            p_healthPoints -= 5;
            Destroy(collision.gameObject);
        }
    }

    //-----------getters and setters ----------------
    //chi
    public void setChi(float value)
    {
        p_chiPoints = value;
    }

    public float getChi()
    {
        return p_chiPoints;
    }

    //health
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

    //speed
    public void setSpeed(float value)
    {
        p_speed = value;
    }
    public float getSpeed()
    {
        return p_speed;
    }    

    //scissor damage
    public void setScissorDamage(int value)
    {
        p_scissorDamage = value;
    }

    public int getScissorDamage()
    {
        return p_scissorDamage;
    }
}

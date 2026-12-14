using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class Scissors : MonoBehaviour
{

    private Rigidbody m_rigidbody;

    // --------- scissor parameters ---------
    private int m_damage = 1;
    public float p_speed = 2.0f;

    //---- audio ----
    AudioManager m_audio;

    //-----movement-----
    public LayerMask p_layerMask;
    private Vector3 m_screenPos;
    private Vector3 m_worldPos;


    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
        m_audio = FindAnyObjectByType<AudioManager>();

    }

    void Update()
    {
        //rotate scissors to look cool
        transform.Rotate(0.0f, 10, 0.0f);

        //translate screen position to world position
        m_screenPos = Input.mousePosition;

        Ray ray = Camera.main.ScreenPointToRay(m_screenPos);

        //FROM NEAR CLIP PLANE, OUTWARDS WITH PROJECTION OF CAMREA.
        m_worldPos = Camera.main.ScreenToWorldPoint(m_screenPos);

        if (Physics.Raycast(ray, out RaycastHit hitData, 100, p_layerMask))
        {
            m_worldPos = hitData.point;
            transform.position = Vector3.MoveTowards(transform.position, m_worldPos, p_speed * Time.deltaTime);
        }



    }

    // ---------collision-----------
    private void OnTriggerEnter(Collider other)
    {
        //if it hits an enemy then 
        if (other.gameObject.CompareTag("Enemy"))
        {
            //get enemy
            Enemy current = other.GetComponent<Enemy>();
            
            //calculate knockback and do damage
            Vector3 knockback = current.transform.position - m_worldPos;

            current.TakeDamage(m_damage, knockback, 3);
            
            //play sound
            m_audio.playSFX(m_audio.grunt);

        }

    }

    //----------getters and setters ----------

    public void setDamage(int value)
    {
        m_damage = value;
    }
}

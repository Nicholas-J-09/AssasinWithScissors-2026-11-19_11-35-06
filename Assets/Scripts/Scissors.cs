using UnityEngine;
using UnityEngine.Assemblies;
using UnityEngine.InputSystem;

public class Scissors : MonoBehaviour
{
    //---------PUBLIC VARS------------
    public float p_speed = 2.0f;

    public LayerMask p_layerMask;

    private int m_damage = 1;
    //-----------PRIVATE VARS-----------

    //---- audio ----
    AudioManager m_audio;

    //-----movement-----
    private Rigidbody m_rigidbody;
    private Vector3 m_screenPos;
    private Vector3 m_worldPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
        m_audio = FindAnyObjectByType<AudioManager>();

    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0.0f, 10, 0.0f);

        m_screenPos = Input.mousePosition;
        //m_screenPos.z = Camera.main.nearClipPlane + 1;

        Ray ray = Camera.main.ScreenPointToRay(m_screenPos);

        //FROM NEAR CLIP PLANE, OUTWARDS WITH PROJECTION OF CAMREA.
        m_worldPos = Camera.main.ScreenToWorldPoint(m_screenPos);
        if (Physics.Raycast(ray, out RaycastHit hitData, 100, p_layerMask))
        {
            m_worldPos = hitData.point;
            transform.position = Vector3.MoveTowards(transform.position, m_worldPos, p_speed * Time.deltaTime);
            //transform.Rotate(m_worldPos, Space.World);

        }



    }

    private void FixedUpdate()
    {
       //Vector2 mousePos = Mouse.current.position.ReadValue();

       //Vector2 scissorVelocity = mousePos / 3.0f;
     //  m_rigidbody.AddForce(new Vector3(scissorVelocity.x, 0.0f, scissorVelocity.y));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {

            Enemy current = other.GetComponent<Enemy>();
            current.TakeDamage(m_damage, transform.forward, 3);
            
            m_audio.playSFX(m_audio.grunt);
            Debug.Log(current.getHealth());

        }

    }

    public void setDamage(int value)
    {
        m_damage = value;
    }
}

using UnityEngine;

public class Chi : MonoBehaviour
{
    //----audio----
    private AudioManager m_audio;
    private Rigidbody m_rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
        m_audio = FindAnyObjectByType<AudioManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            Player current = other.GetComponent<Player>();
            current.setChi(current.getChi() + Random.Range(1, 10));

            //play sound
            m_audio.playSFX(m_audio.collectChi);
            //destroy the chi orb
            Destroy(gameObject);
        }

    }

}

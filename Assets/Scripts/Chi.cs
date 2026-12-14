using UnityEngine;

public class Chi : MonoBehaviour
{
    private Rigidbody m_rigidbody;

    //----audio----
    private AudioManager m_audio;



    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
        m_audio = FindAnyObjectByType<AudioManager>();
    }

    //--------- On trigger --------------
    private void OnTriggerEnter(Collider other)
    {
        //when player walks into chi
        if (other.gameObject.CompareTag("Player"))
        {
            //get player and add random number of chi points to total chi stored
            Player current = other.GetComponent<Player>();
            current.setChi(current.getChi() + Random.Range(1, 10));

            //play sound
            m_audio.playSFX(m_audio.collectChi);

            //destroy the chi
            Destroy(gameObject);
        }

    }

}

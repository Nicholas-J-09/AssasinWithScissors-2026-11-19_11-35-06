using System.Threading;
using UnityEngine;

public class Minion : MonoBehaviour
{
    //----private-----

    Rigidbody m_rigidbody;
    float m_lifetime = 60.0f; // the minion only exists for 1 minute

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //decrease timer
        m_lifetime -= Time.deltaTime;

        if (m_lifetime <= 0.0f)
            Destroy(gameObject);

        Enemy current = FindAnyObjectByType<Enemy>();

        //get direction of where the minion should roll.
        Vector3 diff = current.transform.position - transform.position;
        diff = diff.normalized;

        m_rigidbody.AddForce(diff, ForceMode.Impulse);

    }

    //collision with enemy

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            enemy.TakeDamage(1, new Vector3(0.0f, 10.0f, 0.0f), 1);
        }
    }
}

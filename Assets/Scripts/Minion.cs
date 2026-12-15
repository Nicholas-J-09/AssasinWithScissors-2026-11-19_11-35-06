using System.Threading;
using UnityEngine;

public class Minion : MonoBehaviour
{
    private Rigidbody m_rigidbody;

    // the minion only exists for 1 minute. however, it may be changed or viewed from the editor
    public float p_lifetime = 60.0f;


    void Start()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //decrease timer
        p_lifetime -= Time.deltaTime;

        if (p_lifetime <= 0.0f)
            Destroy(gameObject);

        //get enemy in scene 
        Enemy current = FindAnyObjectByType<Enemy>();

        //if there are no objects in the scene, current will be null, thus
        //getting its tranforms causes errors and i need this check
        if(current != null)
        {
            //get direction of where the minion should roll.
            Vector3 diff = current.transform.position - transform.position;
            diff = diff.normalized;

            //apply force to rigid body towards an enemy
            m_rigidbody.AddForce(diff, ForceMode.Impulse);
        }
    }

    //----------------COLLISIONS ---------------
    private void OnCollisionEnter(Collision collision)
    {
        //do damage to enemies
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();

            //get difference between the two objects positions
            Vector3 knockback = enemy.transform.position - transform.position;

            enemy.TakeDamage(1, knockback, 10);
        }
    }
}

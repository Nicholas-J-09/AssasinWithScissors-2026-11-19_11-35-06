using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    //on collision, the projectile destroys itself
   private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}

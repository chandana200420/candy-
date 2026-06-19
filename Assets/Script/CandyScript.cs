using UnityEngine;

public class CandyScript : MonoBehaviour
{
     void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null && collision.CompareTag("Player"))
        {
            // increment the score
            GameManager.instance.Increment();

            // destroy this candy (not the player)
            Destroy(gameObject);
        }
        else if (collision != null && collision.CompareTag("Boundary"))
        {
            //decrement the live
            GameManager.instance.Decrement();
            Destroy(gameObject);
        }
    }
}

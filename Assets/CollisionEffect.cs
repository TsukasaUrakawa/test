using UnityEngine;

public class CollisionEffect : MonoBehaviour
{
    public GameObject effetPrefab;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) 
        {
            GameObject obj = Instantiate(effetPrefab, collision.contacts[0].point, Quaternion.identity);
            Destroy(obj,0.2f);
        }
    }
}

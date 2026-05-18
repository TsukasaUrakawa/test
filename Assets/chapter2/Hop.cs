using UnityEngine;

public class Hop : MonoBehaviour
{
    public float power = 5; //ジャンプ力
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //rb.AddForce(Vector2.up * power, ForceMode2D.Impulse);
    }

    void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            rb.AddForce(Vector2.up * power, ForceMode2D.Impulse);
        }
    }
    
}

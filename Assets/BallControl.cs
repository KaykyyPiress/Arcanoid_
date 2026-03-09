using UnityEngine;
using UnityEngine.SceneManagement;

public class BallControl : MonoBehaviour
{
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.linearVelocity = new Vector2(0, -6.0f);
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.collider.CompareTag("Player"))
        {
            float speed = 6.0f;
            rb2d.linearVelocity = rb2d.linearVelocity.normalized * speed;
        }

        if (coll.gameObject.CompareTag("Bricks"))
        {
            if (WinManager.instance != null)
            {
                WinManager.instance.BlocoDestruido();
            }

            Destroy(coll.gameObject);
        }
    }

    void Update()
    {
    }
}
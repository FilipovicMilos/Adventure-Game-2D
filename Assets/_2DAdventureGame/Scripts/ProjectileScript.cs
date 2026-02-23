using Beginner2D;
using UnityEngine;

public class ProjectileScript : MonoBehaviour
{

    Rigidbody2D rigidbody2D;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.magnitude > 100.0f) {
            Destroy(gameObject);
        }
        
    }

    public void Launch(Vector2 direction, float force)
    {
        rigidbody2D.AddForce(direction * force);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Projektil se sudario sa: " + collision.gameObject);

        EnemyScript enemy = collision.GetComponent<EnemyScript>();
        if (enemy != null) {
            enemy.Fix();
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}

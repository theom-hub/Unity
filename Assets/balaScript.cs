using UnityEngine;

public class balaScript : MonoBehaviour
{
    public Rigidbody2D bala;

    private int cantRebotes = 0;

    private int maxRebotes = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (bala.linearVelocity != Vector2.zero)
        {
            float angulo = Mathf.Atan2(bala.linearVelocity.y, bala.linearVelocity.x)*Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angulo);
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("pyp"))
        {
            cantRebotes ++;
            bala.linearVelocity = 0.85f*bala.linearVelocity;
        }
        if(cantRebotes >= maxRebotes)
        {
            Destroy(gameObject, 0.25f);
        }
    }
}

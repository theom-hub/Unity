using UnityEngine;

public class DardoScript : MonoBehaviour
{
    private float vel;
    private float ttl;
    private float timer;
    private Collider2D objetivo;
    public SpriteRenderer sr;
    public Sprite[] sprites;
    public Rigidbody2D rb;

    void Update()
    {
        timer -= Time.deltaTime;
        if (objetivo == null || timer <= 0)
        {
            Destroy(gameObject);
            return;
        }
        Vector2 dir = (objetivo.transform.position - transform.position).normalized;
        rb.linearVelocity = dir * vel;
        
        float angulo = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angulo);
    }

    public void SetDardo(TipoDardo tipo, Collider2D objetivoDardo)
    {
        objetivo = objetivoDardo;
        sr.sprite = sprites[(int)tipo];

        if(tipo == TipoDardo.Comun)
        {
            vel = 3f;
            ttl = 2f;
        }
        else if(tipo == TipoDardo.Boomerang)
        {
            vel = 5f;
            ttl = 3f;
            rb.constraints = RigidbodyConstraints2D.None;//agregar en remix
        }
        else if(tipo == TipoDardo.Hielo)
        {
            vel = 2f;
            ttl = 1f;
        }
        else if(tipo == TipoDardo.Bola)
        {
            vel = 8f;
            ttl = 6f;
        }
        else if(tipo == TipoDardo.Estrella)
        {
            vel = 7f;
            ttl = 4f;
            rb.constraints = RigidbodyConstraints2D.None;
        }
        timer = ttl;
    }
}

using UnityEngine;

public class GloboScript : MonoBehaviour
{
    //atributos:
    private float vel;
    private Color color;
    private int vida;
    public Sprite[] sprites;
    public SpriteRenderer sr;

    //otras variables:
    private int proxlugar = 1;
    public static int cantGlobos = 0;

    void Start()
    {
        cantGlobos++;
    }

    void Update()
    {
        Transform proximoLugar = CaminoScript.camino[proxlugar];
        transform.position = Vector3.MoveTowards(transform.position, proximoLugar.position, vel * Time.deltaTime);
        float distancia = Vector2.Distance(transform.position, proximoLugar.position);

        if( distancia < 0.1f)
        {
            if (proxlugar != CaminoScript.camino.Length -1)
            {
                proxlugar++;
            }
            else
            {
                LlegoAlFinal();
            }
        }
    }

    void LlegoAlFinal()
    {
        GameManagerScript.vidas --;
        cantGlobos--;
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Dardo"))
        {
            vida--;
            GameManagerScript.dinero += 10;
            Destroy(collider.gameObject);
            if (vida == 0)
            {
                cantGlobos--;
                Destroy(gameObject);
            }
        }
    }
    public void SetLugar(int lugar)
    {
        proxlugar = lugar;
        transform.position = CaminoScript.camino[proxlugar].position;
    }
    public void Congelar()
    {
        vel = 0;
    }

    public void SetColor(Color c) 
    {
        color = c;
        sr.sprite = sprites[(int)color];
        if (color == Color.Rojo)
        {
            vel = 3f;
            vida = 1;   
        }
        else if (color == Color.Azul)
        {
            vel = 3.5f;
            vida = 2;
        }
        else if (color == Color.Verde)
        {
            vel = 4f;
            vida = 3;
        }
        else if (color == Color.Amarillo)
        {
            vel = 4.5f;
            vida = 4;
        }
        else if (color == Color.Rosado)
        {
            vel = 4.5f;
            vida = 6;
        }
        else if (color == Color.Celeste)
        {
            vel = 6f;
            vida = 10;
        }
        else if (color == Color.Negro)
        {
            vel = 6.5f;
            vida = 15;
        }
        else if (color == Color.Metal)
        {
            vel = 5f;
            vida = 40;
        }
        else if (color == Color.Zebra)
        {
            vel = 9f;
            vida = 35;
        }
    }
}

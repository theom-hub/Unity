using UnityEngine;

public class disparo : MonoBehaviour
{
    public Rigidbody2D bala_0;
    public Transform punta;
    private float fuerza = 15f;
    private int cantBalas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cantBalas = 3;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && cantBalas > 0)
        {
            Disparar();
            cantBalas --;
        }
    }

    void Disparar()
    {
        Rigidbody2D nuevaBala = Instantiate(bala_0, punta.position, punta.rotation);
        nuevaBala.linearVelocity = punta.right*fuerza;
    }
}

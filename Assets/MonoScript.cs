using UnityEngine;

public abstract class MonoScript : MonoBehaviour
{
    //atributos:
    protected float fireRate;
    protected float rango;
    protected TipoDardo tipoDardo;
    public float precio;
    public DardoScript dardoPrefab;

    //otros:
    private float timerFire;
    public LayerMask Globo;

    //superpoder:
    private float cdTimer;
    private float cooldown = 10f;

    void Update()
    {
        timerFire -= Time.deltaTime;
        if (timerFire <= 0)
        {
            BuscarGlobo();
            timerFire =  1f/fireRate;
        }
        cdTimer -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.S) && cdTimer <= 0)
        {
            Superpoder();
            cdTimer = cooldown;
        }
    }
    private void BuscarGlobo()
    {
        Collider2D collider = Physics2D.OverlapCircle(transform.position, rango, Globo);
        if (collider != null)
        {
            Disparar(collider);
        }
    }
    protected abstract void Disparar(Collider2D objetivo);
    protected virtual void Superpoder()
    {
       for(int i = 0; i < 10; i++)
        {
            BuscarGlobo();
        }
    }
}

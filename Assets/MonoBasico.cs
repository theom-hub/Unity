using UnityEngine;

public class MonoBasico : MonoScript
{
    public Transform puntoDisparo;
    void Start()
    {
        fireRate = 1f;
        rango = 1f;
        tipoDardo = TipoDardo.Comun;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, puntoDisparo.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
    }
}

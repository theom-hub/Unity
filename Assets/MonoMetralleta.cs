using UnityEngine;

public class MonoMetralleta : MonoScript
{
    public Transform puntoDisparo;//agregar
    void Start()
    {
        fireRate = 20f;
        rango = 3f;
        tipoDardo = TipoDardo.Comun;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, puntoDisparo.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
    }
}

using UnityEngine;

public class MonoSniper : MonoScript
{
    public Transform puntoDisparo;//agregar
    void Start()
    {
        fireRate = 2f;
        rango = 15f;
        tipoDardo = TipoDardo.Comun;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, puntoDisparo.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
    }
}

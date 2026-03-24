using UnityEngine;

public class MonoSuper : MonoScript
{
    public Transform puntoDisparo;//agregar
    void Start()
    {
        fireRate = 50f;
        rango = 3f;
        tipoDardo = TipoDardo.Comun;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, puntoDisparo.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
    }
}

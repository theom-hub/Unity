using UnityEngine;

public class MonoNinja : MonoScript
{
    public Transform puntoDisparo;//agregar
    void Start()
    {
        fireRate = 5f;
        rango = 3f;
        tipoDardo = TipoDardo.Estrella;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, puntoDisparo.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
    }
}

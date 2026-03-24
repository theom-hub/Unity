using UnityEngine;

public class MonoBoomerang : MonoScript
{
    void Start()
    {
        fireRate = 1.5f;
        rango = 1.5f;
        tipoDardo = TipoDardo.Boomerang;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, transform.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
    }
}

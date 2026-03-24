using UnityEngine;

public class MonoHielo : MonoScript
{
    private GloboScript globo;
    void Start()
    {
        fireRate = 2f;
        rango = 1.5f;
        tipoDardo = TipoDardo.Hielo;
    }
    protected override void Disparar(Collider2D objetivo)
    {
        DardoScript dardo = Instantiate(dardoPrefab, transform.position, Quaternion.identity);
        dardo.SetDardo(tipoDardo, objetivo);
        globo = objetivo.GetComponent<GloboScript>();
    }
    protected override void Superpoder()
    {
        if (globo != null)
        {
            globo.Congelar();
        }     
    }
}

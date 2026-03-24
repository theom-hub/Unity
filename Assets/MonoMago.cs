using UnityEngine;

public class MonoMago : MonoScript
{
    private GloboScript globo;
    void Start()
    {
        fireRate = 4f;
        rango = 2f;
        tipoDardo = TipoDardo.Bola;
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
            globo.SetLugar(1);
        }     
    }
}

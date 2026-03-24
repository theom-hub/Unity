using UnityEngine;

public class ColocarMono : MonoBehaviour
{
    public MonoScript mono;
    private MonoScript monoNuevo;
    private bool colocado = false;
    private float precioMono;
    
    void Update()
    {
        if (!colocado && monoNuevo != null)
        {
            Vector3 posMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            posMouse.z = 0;
            monoNuevo.transform.position = posMouse;
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            colocado = true;
        }
    }

    public void CrearMono()
    {
        precioMono = mono.precio;
        if(precioMono <= GameManagerScript.dinero)
        {
            Vector3 posMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            posMouse.z = 0;
            monoNuevo = Instantiate(mono, posMouse, Quaternion.identity);
            colocado = false;
            GameManagerScript.dinero -= precioMono;
        }
        else
        {
            Debug.Log("Dinero Insuficiente");
        }  
    }
}
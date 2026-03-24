using UnityEngine;
using UnityEngine.UI;

public class UIScript : MonoBehaviour
{
    public Text textoDinero;
    public Text textoVidas;
    void Update()
    {
        textoDinero.text = "$" + GameManagerScript.dinero;
        textoVidas.text = "Vidas: " + GameManagerScript.vidas;
    }
}

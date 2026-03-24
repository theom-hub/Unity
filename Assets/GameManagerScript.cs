using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    public GloboScript globo;
    public int estado = 0;
    public EntradasScript es;
    public static int vidas = 50;
    public static float dinero = 500;

    //atributos de ronda
    private int ronda = 0;
    private int globosRonda;
    private float spawnRate;
    private float timerSpawn;
    private Color mejorGlobo;
    
    void Update()
    {
        if (vidas <= 0 && estado != 4)
        {
            TransicionEstado(4);
            GameOver();
        }
        timerSpawn -= Time.deltaTime;
        if (timerSpawn <= 0 && estado == 1)
        {
            if (globosRonda > 0)
            {
                InstanciarGlobo();
                timerSpawn = 1f/spawnRate;
            }
            else
            {
                TransicionEstado(3);
            }
        }
        //ganar ronda:
        else if(estado == 3 && GloboScript.cantGlobos == 0)
        {
            if (ronda == DatosRonda.maxRonda)
            {
                TransicionEstado(4);
                YouWin();
            }
            else
            {
                TransicionEstado(0);
            }
        }
    }

    public void TransicionEstado(int estadoNuevo)
    {
        int estadoAnterior = estado;
        estado = estadoNuevo;

        if(estadoAnterior == 0 && estado == 1)
        {
            ronda++;
            (spawnRate, globosRonda, mejorGlobo) = DatosRonda.info(ronda);
            timerSpawn = 1f/spawnRate;
        }
        else if( (estadoAnterior == 1 || estadoAnterior == 3) && estado == 2)
        {
            PausarJuego(true);
        }
        else if(estadoAnterior == 2 && (estado == 1 || estado == 3))
        {
            PausarJuego(false);
        }
        else if( estadoAnterior == 3 && estado == 0)
        {
            es.SetStart();
        }
        else if(estadoAnterior == 4 && estado == 0)
        {
            //reinicializar todo
        }
    }
    void InstanciarGlobo()
    {
        int col = Random.Range(0, (int)mejorGlobo + 1);
        GloboScript g =Instantiate(globo, CaminoScript.camino[0].position, Quaternion.identity);
        g.SetColor((Color)col);
        globosRonda--;
    }
    void GameOver()
    {
        Debug.Log("¡GAME OVER!");
    }
    void YouWin()
    {
        Debug.Log("¡GANASTE!");
    }
    void PausarJuego(bool pausa)
    {
        if (pausa)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
}


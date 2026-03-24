using UnityEngine;

public static class DatosRonda
{
    public static int maxRonda = 6;
    public static (float spawnRate, int globosRonda, Color mejorGlobo) info(int ronda)
    {
        if (ronda == 1)
        {
            return (1f, 10, Color.Azul);
        }
        else if (ronda == 2)
        {
            return (1f, 25, Color.Azul);
        }
        else if (ronda == 3)
        {
            return (1f, 45, Color.Amarillo);
        }
        else if (ronda == 4)
        {
            return (1.5f, 60, Color.Amarillo);
        }
        else if (ronda == 5)
        {
            return (2f, 80, Color.Rosado);
        }
        else if (ronda == 6)
        {
            return (10f, 150, Color.Zebra);
        }
        return(1f, 1, Color.Rojo);//si o si tiene que devolver algo
    }
}

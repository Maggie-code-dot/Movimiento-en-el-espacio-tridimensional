using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public int puntosActuales = 0;
    public int recordPuntos;
    public TextMeshProUGUI textoPuntos;
    public TextMeshProUGUI textoRecord;

    void Start()
    {
        // Para cargar datos: Recupera el record guardado
        recordPuntos = PlayerPrefs.GetInt("HighScore", 0);
        ActualizarInterfaz();
    }

    public void SumarPuntos(int cantidad)
    {
        puntosActuales += cantidad;

        // DIFICULTAD PROGRESIVA: Si quiero que el juego sea más difícil, 
        // puedo aumentar la velocidad de caída aquí.

        if (puntosActuales > recordPuntos)
        {
            recordPuntos = puntosActuales;
            // Para guardar datos: Persistencia del record
            PlayerPrefs.SetInt("HighScore", recordPuntos);
        }
        ActualizarInterfaz();
    }

    void ActualizarInterfaz()
    {
        textoPuntos.text = "Puntos: " + puntosActuales;
        textoRecord.text = "Record: " + recordPuntos;
    }
}

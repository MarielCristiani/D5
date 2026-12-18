using UnityEngine;

public class Consumible : MonoBehaviour
{
    public enum TipoConsumible { Vive100, Cigarro }

    [Header("Configuración")]
    [SerializeField] private TipoConsumible tipo = TipoConsumible.Vive100;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private float recuperacionNoche1 = 25f; // Recupera 25% por trago/calada

    [Header("2 Botellas / Cigarros x 3 usos = 6 usos")]
    [SerializeField] private int usosPorUnidad = 3;
    [SerializeField] private int unidadesTotales = 2;
    [SerializeField] private GameObject modeloUnidad1; // Opcional: primera botella/cigarro
    [SerializeField] private GameObject modeloUnidad2; // Opcional: segunda botella/cigarro

    private int usosRestantes;

    void Start()
    {
        usosRestantes = usosPorUnidad * unidadesTotales; // Empieza en 6 usos
    }

    // Se ejecuta al hacer clic sobre este objeto (necesita un Collider)
    private void OnMouseDown()
    {
        if (usosRestantes <= 0 || playerStats == null || playerStats.estaMuerto) return;

        usosRestantes--;

        if (tipo == TipoConsumible.Vive100)
        {
            playerStats.TomarVive100(recuperacionNoche1);
            Debug.Log("Trago de Vive100 (+25% sueño). Usos restantes: " + usosRestantes);
        }
        else
        {
            playerStats.FumarCigarro(recuperacionNoche1);
            Debug.Log("Calada de cigarro (+25% sanidad). Usos restantes: " + usosRestantes);
        }

        // Oculta la primera botella/cigarro al acabarse los primeros 3 usos
        if (usosRestantes == usosPorUnidad && modeloUnidad1 != null)
        {
            modeloUnidad1.SetActive(false);
        }

        // Oculta la segunda (y desactiva el botón) al llegar a 0 usos
        if (usosRestantes <= 0)
        {
            if (modeloUnidad2 != null) modeloUnidad2.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}
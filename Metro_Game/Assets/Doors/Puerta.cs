using UnityEngine;

public class Puerta : MonoBehaviour
{
    [SerializeField] private Vector3 OpenPos;  // Coordenadas locales abierta
    [SerializeField] private Vector3 ClosePos; // Coordenadas locales cerrada
    [SerializeField] private float DoorSpeed = 5f;

    [Header("Penalización de Sanidad")]
    [SerializeField] private PlayerStats playerStats;         // Arrastra aquí el objeto con PlayerStats
    [SerializeField] private float tiempoAntesDeDrenar = 0f;  // 0 = baja en cuanto se cierra (o pon 10 si quieres margen)
    [SerializeField] private float drenajePorSegundo = 2f;    // Cuánta sanidad quita por segundo con 1 puerta cerrada
    [SerializeField] private float multiplicadorDosPuertas = 1.5f; // Extra cuando las 2 están cerradas
    private float tiempoCerrada = 0f;

    private bool yaContada = false;
    private static int puertasCerradas = 0;

    public bool IsOpen;

    void Start()
    {
        transform.localPosition = OpenPos;
        IsOpen = true;

        if (playerStats == null)
        {
            playerStats = FindAnyObjectByType<PlayerStats>();
        }
    }

    void Update()
    {
        if (IsOpen)
        {
            if (yaContada)
            {
                puertasCerradas = Mathf.Max(0, puertasCerradas - 1);
                yaContada = false;
            }

            tiempoCerrada = 0f; // Reinicia el contador al abrir la puerta

            if (transform.localPosition != OpenPos)
            {
                if (Vector3.Distance(transform.localPosition, OpenPos) <= 0.0001f)
                {
                    transform.localPosition = OpenPos;
                }
                else
                {
                    transform.localPosition = Vector3.Lerp(transform.localPosition, OpenPos, DoorSpeed * Time.deltaTime);
                }
            }
        }
        else
        {
            if (!yaContada)
            {
                puertasCerradas++;
                yaContada = true;
            }

            // Suma el tiempo que la puerta lleva cerrada
            tiempoCerrada += Time.deltaTime;

            // Si pasa del tiempo configurado, drena sanidad
            if (tiempoCerrada >= tiempoAntesDeDrenar && playerStats != null)
            {
                float drenaje = drenajePorSegundo;

                if (puertasCerradas >= 2)
                {
                    drenaje *= multiplicadorDosPuertas;
                }

                playerStats.PerderSanidad(drenaje * Time.deltaTime);
            }

            if (transform.localPosition != ClosePos)
            {
                if (Vector3.Distance(transform.localPosition, ClosePos) <= 0.0001f)
                {
                    transform.localPosition = ClosePos;
                }
                else
                {
                    transform.localPosition = Vector3.Lerp(transform.localPosition, ClosePos, DoorSpeed * Time.deltaTime);
                }
            }
        }
    }

    void OnDisable()
    {
        if (yaContada)
        {
            puertasCerradas = Mathf.Max(0, puertasCerradas - 1);
            yaContada = false;
        }
    }
}
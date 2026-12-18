using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Opción para ocultar/mostrar en la Demo")]
    [SerializeField] private bool mostrarBarrasDemo = true;
    [SerializeField] private GameObject panelBarrasDemo;

    [Header("Sueño (100 = despierto, 0 = dormido/mueres)")]
    [Range(0f, 100f)] public float sueno = 100f;
    [SerializeField] private float drenajeSuenoPorSegundo = 1.5f;
    [SerializeField] private Slider barraSueno;

    [Header("Párpados (Parpadeo por debajo de 40)")]
    [SerializeField] private RectTransform parpadoSuperior;
    [SerializeField] private RectTransform parpadoInferior;
    [SerializeField] private float umbralParpadeo = 40f;
    [SerializeField] private float alturaMaxParpado = 540f;
    [SerializeField] private float velocidadParpadeoMin = 1.5f;
    [SerializeField] private float velocidadParpadeoMax = 6f;
    private float faseParpadeo = 0f;

    [Header("Sanidad (100 = bien, 0 = colapsas/mueres)")]
    [Range(0f, 100f)] public float sanidad = 100f;
    [SerializeField] private Slider barraSanidad;
    [SerializeField] private Image bordeRojo;
    [SerializeField] private Image pantallaRojaFinal;
    [SerializeField] private float opacidadMaxRojo = 0.85f;

    [Header("Estado")]
    public bool estaMuerto = false;

    void Start()
    {
        ActualizarVisibilidadBarras();
    }

    void OnValidate()
    {
        ActualizarVisibilidadBarras();
    }

    void Update()
    {
        if (estaMuerto) return;

        // 1. El sueño baja constantemente con el tiempo
        sueno = Mathf.Clamp(sueno - drenajeSuenoPorSegundo * Time.deltaTime, 0f, 100f);

        // 2. Actualiza las barras de la demo
        if (barraSueno != null) barraSueno.value = sueno / 100f;
        if (barraSanidad != null) barraSanidad.value = sanidad / 100f;

        // 3. Efecto de párpados (abiertos arriba de 40, se cierran por completo al parpadear)
        ActualizarParpados();

        // 4. Efecto de borde rojo + pantalla roja final (Sanidad)
        ActualizarEfectoSanidad();

        // 5. Condición de muerte
        if (sueno <= 0f || sanidad <= 0f)
        {
            Morir();
        }
    }

    private void ActualizarParpados()
    {
        if (parpadoSuperior == null || parpadoInferior == null) return;

        float cierre = 0f;

        if (sueno <= 0f)
        {
            cierre = 1f;
        }
        else if (sueno < umbralParpadeo)
        {
            float intensidad = 1f - (sueno / umbralParpadeo);
            float velocidadActual = Mathf.Lerp(velocidadParpadeoMin, velocidadParpadeoMax, intensidad);
            faseParpadeo += Time.deltaTime * velocidadActual;

            cierre = (1f - Mathf.Cos(faseParpadeo)) * 0.5f;
        }
        else
        {
            cierre = 0f;
            faseParpadeo = 0f;
        }

        float posYSuperior = Mathf.Lerp(alturaMaxParpado, 0f, cierre);
        float posYInferior = Mathf.Lerp(-alturaMaxParpado, 0f, cierre);

        parpadoSuperior.anchoredPosition = new Vector2(0f, posYSuperior);
        parpadoInferior.anchoredPosition = new Vector2(0f, posYInferior);
    }

    private void ActualizarEfectoSanidad()
    {
        // Va de 0 (sanidad en 100) a 1 (sanidad en 0)
        float porcentajeLocura = 1f - (sanidad / 100f);

        // Borde tipo migraña: sube progresivamente desde 100 hasta 0
        if (bordeRojo != null)
        {
            Color colorBorde = bordeRojo.color;
            colorBorde.a = Mathf.Lerp(0f, opacidadMaxRojo, porcentajeLocura);
            bordeRojo.color = colorBorde;
        }

        // Pantalla roja completa: sube al mismo tiempo que la migraña hasta 100% opaca en 0
        if (pantallaRojaFinal != null)
        {
            Color colorFinal = pantallaRojaFinal.color;
            colorFinal.a = Mathf.Clamp01(porcentajeLocura);
            pantallaRojaFinal.color = colorFinal;
        }
    }

    private void ActualizarVisibilidadBarras()
    {
        if (panelBarrasDemo != null)
            panelBarrasDemo.SetActive(mostrarBarrasDemo);
    }

    // --- FUNCIONES PARA POWER-UPS ---
    public void TomarVive100(float cantidad = 25f)
    {
        sueno = Mathf.Clamp(sueno + cantidad, 0f, 100f);
    }

    public void FumarCigarro(float cantidad = 25f)
    {
        sanidad = Mathf.Clamp(sanidad + cantidad, 0f, 100f);
    }

    // --- FUNCIÓN PARA PENALIZACIONES ---
    public void PerderSanidad(float cantidad)
    {
        sanidad = Mathf.Clamp(sanidad - cantidad, 0f, 100f);
    }

    private void Morir()
    {
        estaMuerto = true;
        Debug.Log(sueno <= 0f ? "Te quedaste dormido (Sueño en 0)." : "Colapsaste (Sanidad en 0).");
    }
}
using UnityEngine; // Herramientas base de Unity

public class CameraLook : MonoBehaviour
{
    [SerializeField] private float CameraSensitivity = 100f; // Velocidad de giro
    [SerializeField] private float MinLookDist;              // Límite izquierdo en grados
    [SerializeField] private float MaxLookDist;              // Límite derecho en grados

    [SerializeField] private float anguloAtras = 180f;       // Ángulo para mirar atrás
    [SerializeField] private float velocidadGiro = 10f;      // Qué tan rápido gira con Espacio

    float camlookDistance;     // Ángulo horizontal actual de la cámara
    bool mirandoAtras = false; // Saber si estás viendo atrás o al frente

    void Start()
    {
        camlookDistance = transform.localRotation.y; // Guarda la rotación inicial en Y
    }

    void Update()
    {
        // Si presionas Espacio, cambia entre mirar atrás y mirar al frente
        if (Input.GetKeyDown(KeyCode.Space))
        {
            mirandoAtras = !mirandoAtras;
        }

        if (mirandoAtras)
        {
            // Gira suavemente hacia el ángulo de atrás (180°)
            Quaternion rotacionAtras = Quaternion.Euler(0f, anguloAtras, 0f);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, rotacionAtras, velocidadGiro * Time.deltaTime);
        }
        else
        {
            // Suma el movimiento del mouse y lo limita entre el mínimo y máximo
            camlookDistance = Mathf.Clamp(camlookDistance + Input.GetAxis("Mouse X") * CameraSensitivity, MinLookDist, MaxLookDist);

            // Regresa suavemente al ángulo del frente que tenías con el mouse
            Quaternion rotacionFrente = Quaternion.Euler(0f, camlookDistance, 0f);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, rotacionFrente, velocidadGiro * Time.deltaTime);
        }
    }
}
using UnityEngine; // Herramientas base de Unity

public class CameraLook : MonoBehaviour
{
    [SerializeField] private float CameraSensitivity = 100f; // Velocidad de giro
    [SerializeField] private float MinLookDist;              // Límite izquierdo en grados
    [SerializeField] private float MaxLookDist;              // Límite derecho en grados

    float camlookDistance; // Ángulo horizontal actual de la cámara

    void Start()
    {
        camlookDistance = transform.localRotation.y; // Guarda la rotación inicial en Y
    }

    void Update()
    {
        // Suma el movimiento del mouse y lo limita entre el mínimo y máximo
        camlookDistance = Mathf.Clamp(camlookDistance + Input.GetAxis("Mouse X") * CameraSensitivity, MinLookDist, MaxLookDist);

        // Aplica la rotación horizontal (eje Y) a la cámara
        transform.localRotation = Quaternion.Euler(0f, camlookDistance, 0f);
    }
}
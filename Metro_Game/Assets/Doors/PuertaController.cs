using UnityEngine; // Herramientas base de Unity

public class PuertaController : MonoBehaviour
{
    [SerializeField] private Puerta puerta; // Referencia al script Puerta 

    // Se ejecuta al hacer clic sobre este objeto 
    private void OnMouseDown()
    {
        // Cambia el estado de IsOpen al contrario: si está true pasa a false
        puerta.IsOpen = !puerta.IsOpen;
    }
}
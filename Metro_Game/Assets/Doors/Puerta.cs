using UnityEngine;

public class Puerta : MonoBehaviour
{
    [SerializeField] private Vector3 OpenPos;  // Coordenadas locales abierta
    [SerializeField] private Vector3 ClosePos; // Coordenadas locales cerrada
    [SerializeField] private float DoorSpeed = 5f;

    public bool IsOpen;

    void Start()
    {
        transform.localPosition = OpenPos;
        IsOpen = true;
    }

    void Update()
    {
        if (IsOpen)
        {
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
}
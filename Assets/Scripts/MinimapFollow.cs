using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [Header("Main Camera del XR Origin")]
    public Transform target;

    [Header("Configuración")]
    public float height = 80f;
    public float smoothSpeed = 8f;
    public bool rotateWithPlayer = true;

    void LateUpdate()
    {
        if (target == null)
            return;

        // Seguir al jugador
        Vector3 newPos = target.position;
        newPos.y = height;

        transform.position = Vector3.Lerp(
            transform.position,
            newPos,
            smoothSpeed * Time.deltaTime);

        // Mirar hacia abajo
        if (rotateWithPlayer)
        {
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.Euler(90f, target.eulerAngles.y, 0f),
                smoothSpeed * Time.deltaTime);
        }
        else
        {
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }
}
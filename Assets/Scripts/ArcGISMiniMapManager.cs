using UnityEngine;

public class ArcGISMiniMapManager : MonoBehaviour
{
    [Header("Usuario")]
    public Transform player;

    [Header("Punto Azul")]
    public Transform userMarker;

    [Header("Altura")]
    public float markerHeight = 2f;

    void Update()
    {
        if (player == null || userMarker == null)
            return;

        Vector3 pos = player.position;

        userMarker.position = new Vector3(
            pos.x,
            markerHeight,
            pos.z
        );
    }
}
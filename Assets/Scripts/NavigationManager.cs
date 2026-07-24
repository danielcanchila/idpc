using TMPro;
using UnityEngine;

public class NavigationManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private RectTransform directionArrow;
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private TMP_Text instructionText;

    [Header("Configuración")]
    [SerializeField] private float arrivalDistance = 20f;

    private bool changingPOI = false;

    private void Update()
    {
        if (LocationManager.Instance == null || !LocationManager.Instance.IsReady)
            return;

        if (POIManager.Instance == null || !POIManager.Instance.IsLoaded)
            return;

        POIData poi = POIManager.Instance.CurrentPOI;

        if (poi == null)
            return;

        double currentLat = LocationManager.Instance.Latitude;
        double currentLon = LocationManager.Instance.Longitude;

        // Distancia al POI
        float distance = CalculateDistance(
            currentLat,
            currentLon,
            poi.latitude,
            poi.longitude);

        distanceText.text = distance.ToString("F0") + " m";

        // Nombre del destino
        instructionText.text = "Dirígete hacia:\n" + poi.nombre;

        // Dirección hacia el POI
        float bearing = CalculateBearing(
            currentLat,
            currentLon,
            poi.latitude,
            poi.longitude);

        float heading = LocationManager.Instance.Heading;

        float angle = Mathf.DeltaAngle(heading, bearing);

        directionArrow.localEulerAngles = new Vector3(0, 0, -angle);

        // Llegó al POI
        if (!changingPOI && distance <= arrivalDistance)
        {
            StartCoroutine(ChangeToNextPOI());
        }
    }

    private System.Collections.IEnumerator ChangeToNextPOI()
    {
        changingPOI = true;

        Debug.Log("Llegaste al POI.");

        yield return new WaitForSeconds(2f);

        if (!POIManager.Instance.IsLastPOI())
        {
            POIManager.Instance.NextPOI();
        }
        else
        {
            instructionText.text = "Recorrido finalizado";
        }

        changingPOI = false;
    }

    float CalculateBearing(double lat1, double lon1, double lat2, double lon2)
    {
        float dLon = Mathf.Deg2Rad * (float)(lon2 - lon1);

        float y = Mathf.Sin(dLon) * Mathf.Cos(Mathf.Deg2Rad * (float)lat2);

        float x =
            Mathf.Cos(Mathf.Deg2Rad * (float)lat1) *
            Mathf.Sin(Mathf.Deg2Rad * (float)lat2) -
            Mathf.Sin(Mathf.Deg2Rad * (float)lat1) *
            Mathf.Cos(Mathf.Deg2Rad * (float)lat2) *
            Mathf.Cos(dLon);

        float bearing = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        return (bearing + 360f) % 360f;
    }

    float CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        float R = 6371000f;

        float dLat = Mathf.Deg2Rad * (float)(lat2 - lat1);
        float dLon = Mathf.Deg2Rad * (float)(lon2 - lon1);

        float a =
            Mathf.Sin(dLat / 2) * Mathf.Sin(dLat / 2) +
            Mathf.Cos(Mathf.Deg2Rad * (float)lat1) *
            Mathf.Cos(Mathf.Deg2Rad * (float)lat2) *
            Mathf.Sin(dLon / 2) *
            Mathf.Sin(dLon / 2);

        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));

        return R * c;
    }
}
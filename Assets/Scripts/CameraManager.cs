using UnityEngine;
using UnityEngine.UI;

public class CameraManager : MonoBehaviour
{
    [Header("Vista donde se mostrará la cámara")]
    public RawImage cameraView;

    private WebCamTexture webcamTexture;

    void Start()
    {
        // ¿El teléfono tiene cámaras?
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No se encontró ninguna cámara.");
            return;
        }

        // Mostrar todas las cámaras encontradas
        foreach (var cam in WebCamTexture.devices)
        {
            Debug.Log("Cámara encontrada: " + cam.name);
        }

        // Crear la cámara (por defecto usa la primera)
        webcamTexture = new WebCamTexture();

        // Asignarla al RawImage
        cameraView.texture = webcamTexture;

        // Ajustar para que el video llene el RawImage
        cameraView.material = null;

        // Iniciar la cámara
        webcamTexture.Play();

        Debug.Log("Cámara iniciada correctamente.");
    }

    void OnDestroy()
    {
        if (webcamTexture != null)
            webcamTexture.Stop();
    }
}
using UnityEngine;
using UnityEngine.Android;
using Whisper;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems; // NECESARIO para detectar si tocas UI

public class ComandanteVoz : MonoBehaviour
{
    [Header("Whisper")]
    public WhisperManager whisper;

    [Header("UI References")]
    public Image imagenDelBoton;       
    public TextMeshProUGUI textoBoton;      

    private AudioClip clipGrabacion;
    private string microfonoActual;
    private Guerrero guerreroSeleccionado;
    
    private bool grabando = false;
    private Color colorOriginal;
    private string textoOriginal;

    void Start()
    {
        // Configuración inicial igual que antes...
        if (imagenDelBoton != null) colorOriginal = imagenDelBoton.color;
        if (textoBoton != null) textoOriginal = textoBoton.text;

        #if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
            Permission.RequestUserPermission(Permission.Microphone);
        #endif

        // Pre-cargar micrófono
        if (Microphone.devices.Length > 0)
             microfonoActual = Microphone.devices[0];
    }

    void Update()
    {
        // --- LOGICA 100% ANDROID (TOUCH) ---
        
        // Si hay al menos un dedo tocando la pantalla
        if (Input.touchCount > 0)
        {
            Touch toque = Input.GetTouch(0);

            // Solo actuamos cuando el dedo "empieza" a tocar (Phase.Began)
            if (toque.phase == TouchPhase.Began)
            {
                // IMPORTANTE: ¿El dedo está tocando el botón de la UI?
                // Si es así, NO lanzamos el rayo al mundo 3D.
                if (EventSystem.current.IsPointerOverGameObject(toque.fingerId))
                {
                    return; // Salimos de la función, no seleccionamos guerreros
                }

                // Si no es UI, lanzamos rayo para seleccionar guerrero
                Ray ray = Camera.main.ScreenPointToRay(toque.position);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    Guerrero g = hit.collider.GetComponent<Guerrero>();
                    if (g != null)
                    {
                        if (guerreroSeleccionado != null) guerreroSeleccionado.Seleccionar(false);
                        guerreroSeleccionado = g;
                        guerreroSeleccionado.Seleccionar(true);
                        ActualizarTexto("Guerrero seleccionado.");
                    }
                }
            }
        }
    }

    // Esta función la llama el Botón desde el Inspector
    public void AlternarGrabacion()
    {
        if (!grabando)
        {
            // INICIAR
            if (microfonoActual != null)
            {
                clipGrabacion = Microphone.Start(microfonoActual, false, 10, 16000);
                grabando = true;

                if(imagenDelBoton) imagenDelBoton.color = Color.red;
                if(textoBoton) textoBoton.text = "DETENER";
                ActualizarTexto("Escuchando...");
            }
        }
        else
        {
            // PARAR
            if (Microphone.IsRecording(microfonoActual))
            {
                Microphone.End(microfonoActual);
            }
            grabando = false;

            if(imagenDelBoton) imagenDelBoton.color = colorOriginal;
            if(textoBoton) textoBoton.text = textoOriginal;

            ProcesarVoz();
        }
    }
    
    // ... (El resto del código ProcesarVoz y ActualizarTexto sigue igual) ...
     async void ProcesarVoz()
    {
        ActualizarTexto("Analizando...");
        try
        {
            var resultado = await whisper.GetTextAsync(clipGrabacion);
            ActualizarTexto("Orden: " + resultado.Result);

            if (guerreroSeleccionado != null)
                guerreroSeleccionado.EjecutarOrden(resultado.Result);
        }
        catch (System.Exception e)
        {
            ActualizarTexto("Error: " + e.Message);
        }
    }

    void ActualizarTexto(string mensaje)
    {
        Debug.Log(mensaje);
    }
}
# Reconocimiento-del-habla

# 🎙️ Sistema de Control de Unidades por Voz (Unity + Whisper)

Este proyecto implementa un sistema de interacción para juegos móviles (Android) donde el jugador puede seleccionar unidades ("Guerreros") y darles órdenes mediante comandos de voz. El reconocimiento de voz se procesa localmente utilizando la integración de **OpenAI Whisper**.

---

## 📂 Archivos Principales

El sistema se basa en la interacción entre dos scripts:

1.  **`ComandanteVoz.cs`** (Gestor): Maneja la entrada (input), la grabación y la IA.
2.  **`Guerrero.cs`** (Entidad): Recibe las órdenes y ejecuta las acciones.

---

## 🧠 1. ComandanteVoz.cs (El Cerebro)
Este script actúa como el controlador central. Sus funciones se dividen en tres pilares:

### A. Gestión de Input (Toques en Pantalla)
El script detecta toques en la pantalla de Android para seleccionar unidades, pero incluye una protección vital para la interfaz de usuario (UI).

* **Detección:** Usa `Input.GetTouch(0)` para rastrear el dedo del usuario.
* **Filtro de UI:** Antes de lanzar un rayo al mundo 3D, verifica `EventSystem.current.IsPointerOverGameObject`.
    * *¿Por qué?* Esto evita que, al tocar el botón de "Grabar", el juego interprete que también quieres seleccionar un guerrero que esté detrás del botón.
* **Selección:** Si el toque es válido, lanza un `Raycast`. Si golpea un objeto con el script `Guerrero`, llama al método `Seleccionar(true)` de esa unidad.

### B. Grabación de Audio
Gestiona el ciclo de vida del micrófono:
* **Permisos:** Solicita permisos de micrófono en tiempo de ejecución (específico para Android).
* **Lógica del Botón (`AlternarGrabacion`):**
    * **Inicio:** Comienza a grabar con `Microphone.Start` (Buffer de 10s a 16kHz) y cambia el botón a rojo (feedback visual).
    * **Fin:** Detiene la grabación y envía el `AudioClip` a procesar.

### C. Inteligencia Artificial (Whisper)
El método asíncrono `ProcesarVoz` es el puente con la IA:
1.  Envía el audio grabado a `whisper.GetTextAsync()`.
2.  Recibe la transcripción en texto (String).
3.  Envía ese texto limpio a la unidad seleccionada mediante `guerreroSeleccionado.EjecutarOrden()`.

---

## ⚔️ 2. Guerrero.cs (El Ejecutor)
Este script va adjunto a los personajes. No sabe nada de micrófonos ni de IA, solo sabe recibir texto y actuar.

### A. Feedback Visual
* **`Seleccionar(bool)`:** Cambia el color del material (Verde/Blanco) para que el jugador sepa a quién está comandando.

### B. Interpretación de Comandos
El método `EjecutarOrden(string orden)` contiene la lógica de palabras clave.
1.  **Normalización:** Convierte todo el texto a minúsculas (`ToLower()`) para evitar errores si Whisper escribe "Atacar" o "atacar".
2.  **Búsqueda de Keywords:** Busca palabras específicas dentro de la frase para activar "Triggers" del componente `Animator`:

| Palabra Clave (Voz) | Acción (Código) | Trigger Animator |
| :--- | :--- | :--- |
| "atacar", "ataque" | Atacar al enemigo | `SetTrigger("Atacar")` |
| "defensa", "escudo" | Cubrirse | `SetTrigger("Defender")` |
| "muere", "muerte" | Simular muerte | `SetTrigger("muerte")` |

---

## 🔄 Flujo de Uso (Paso a Paso)

1.  **Selección:** El usuario toca un guerrero en la pantalla -> El guerrero se ilumina en verde.
2.  **Grabación:** El usuario presiona el botón de UI -> El micrófono se abre.
3.  **Comando:** El usuario dice: *"¡Guerrero, necesito un ataque fuerte!"*.
4.  **Procesamiento:** El usuario suelta/apaga el botón -> Whisper transcribe el audio a texto.
5.  **Ejecución:** El script detecta la palabra "ataque" dentro de la frase y el guerrero ejecuta la animación de golpe.

---

## ⚙️ Requisitos de Configuración en Unity

Para que estos scripts funcionen correctamente:

1.  **Scene Setup:** Debes tener un `EventSystem` en la escena.
2.  **Inspector de `ComandanteVoz`:**
    * Asigna la referencia al `WhisperManager`.
    * Asigna las referencias de UI (Imagen y Texto del botón).
3.  **Animator:** El `AnimatorController` de tus guerreros debe tener los Triggers exactos: "Atacar", "Defender", "muerte".

## Resultado

https://github.com/user-attachments/assets/b0655dc0-84b4-4da7-a8d2-b9228e7e1d1f


using UnityEngine;

public class Guerrero : MonoBehaviour
{
    private Animator animator;
    private Renderer rend;

    void Start()
    {
        animator = GetComponent<Animator>();
        rend = GetComponentInChildren<Renderer>();
    }

    public void Seleccionar(bool estado)
    {
        // Feedback visual simple (cambia de color al seleccionarse)
        rend.material.color = estado ? Color.green : Color.white;
    }

    public void EjecutarOrden(string orden)
    {
        // Convertimos a minúsculas para facilitar la comparación
        orden = orden.ToLower();

        if (orden.Contains("atacar") || orden.Contains("ataque"))
        {
            Debug.Log("Guerrero Atacando");
            // Activo la animacion del guerrero
            animator.SetTrigger("Atacar");
        }
        else if (orden.Contains("defensa") || orden.Contains("escudo"))
        {
            Debug.Log("Guerrero Cubriéndose");
            animator.SetTrigger("Defender");
        }
        else if (orden.Contains("muere") || orden.Contains("muerte"))
        {
            Debug.Log("Guerrero Cayendo");
            animator.SetTrigger("muerte");
        }
    }
}
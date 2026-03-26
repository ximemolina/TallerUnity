using UnityEngine;


public class ColorArea : MonoBehaviour
{
    public Color targetColor = Color.green; // color que debe coincidir
    public Renderer[] visualRenderers;      // lista de hijos visuales

    private void OnTriggerEnter(Collider other)
    {
        Renderer objRenderer = other.GetComponent<Renderer>();

        if (objRenderer != null)
        {
            Color objectColor = objRenderer.material.color;

            if (objectColor == targetColor)
            {
                // Cambiar todos los hijos a verde
                foreach (Renderer r in visualRenderers)
                {
                    r.material.color = Color.green;
                }
            }
            else
            {
                // Cambiar todos los hijos a rojo
                foreach (Renderer r in visualRenderers)
                {
                    r.material.color = Color.red;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Resetear todos los hijos a blanco
        foreach (Renderer r in visualRenderers)
        {
            r.material.color = Color.white;
        }
    }
}

using UnityEngine;

public class RespawnObject : MonoBehaviour
{
    public GameObject objeto;
    public GameObject spawnPoint;

    public void Spawnear()
    {
        Debug.Log("Botón presionado");
        Debug.Log("objeto: " + objeto);
        Debug.Log("spawnPoint: " + spawnPoint);
        Instantiate(objeto, spawnPoint.transform.position, spawnPoint.transform.rotation);
    }
}
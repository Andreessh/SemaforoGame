using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    // Bloque de variables
    public GameObject[] bloquesColores;

    private bool flag = false;
    private Coroutine miCorrutina;

    // Corrutina del modo automático
    private IEnumerator CorrutinaRotarAutomatico()
    {
        while (flag == true)
        {
            CambiarARojo();
            yield return new WaitForSeconds(0.5f);

            CambiarAAmarillo();
            yield return new WaitForSeconds(0.5f);

            CambiarAVerde();
            yield return new WaitForSeconds(0.5f);
        }
    }

    // Función que inicia la corrutina
    public void RotarAutomatico()
    {
        if (flag == false)
        {
            flag = true;

            miCorrutina = StartCoroutine(
                CorrutinaRotarAutomatico());
        }
    }

    // Función que detiene la corrutina
    public void DetenerCorrutinas()
    {
        StopAllCoroutines();
        flag = false;
        miCorrutina = null;
    }

    // Encender el rojo
    public void CambiarARojo()
    {
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    // Encender el amarillo
    public void CambiarAAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    // Encender el verde
    public void CambiarAVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }

    // Apagar todas las luces
    public void ApagarLuces()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }
}
using UnityEngine;

public class AbrirMenus : MonoBehaviour
{
    // Bloque de variables
    public bool estaAbierto = false;
    public GameObject panelOpciones;

    private void Start()
    {
        estaAbierto = panelOpciones.activeSelf;
    }

    public void FuncionAbrirMenuOpciones()
    {
        if (estaAbierto == true)
        {
            estaAbierto = false;
            panelOpciones.SetActive(false);

            Debug.Log("El menú está cerrado");
        }
        else
        {
            estaAbierto = true;
            panelOpciones.SetActive(true);

            Debug.Log("El menú está abierto");
        }
    }

    public void CerrarMenu()
    {
        estaAbierto = false;
        panelOpciones.SetActive(false);
    }
}
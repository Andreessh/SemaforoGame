using UnityEngine;

public class CambiarModo : MonoBehaviour
{
 
    public ModoAuto SModoAuto;
    public AbrirMenus menus;

    // Bloque de variables
    public GameObject botonAuto;
    public GameObject botonManual;
    public GameObject botonRojo;
    public GameObject botonAmarillo;
    public GameObject botonVerde;
    public GameObject botonStart;

    private void Start()
    {
        Reiniciar();
    }

    // Función del botón manual del menú
    public void CambiarManual()
    {
        Debug.Log("Modo manual");

        SModoAuto.DetenerCorrutinas();

        if (botonStart != null)
        {
            botonStart.SetActive(false);
        }

        botonAuto.SetActive(false);
        botonManual.SetActive(true);

        PulsarRojo();
    }

    // Función del botón automático del menú
    public void CambiarAuto()
    {
        Debug.Log("Modo automático");

        SModoAuto.DetenerCorrutinas();

        if (botonStart != null)
        {
            botonStart.SetActive(false);
        }

        botonManual.SetActive(false);
        botonAuto.SetActive(true);

        SModoAuto.CambiarARojo();
    }

    // Función del botón reiniciar
    public void Reiniciar()
    {
        Debug.Log("Reiniciar");

        SModoAuto.DetenerCorrutinas();

        if (botonStart != null)
        {
            SModoAuto.ApagarLuces();

            botonManual.SetActive(false);
            botonAuto.SetActive(false);
            botonStart.SetActive(true);
        }
        else
        {
            CambiarManual();
        }

        if (menus != null)
        {
            menus.CerrarMenu();
        }
    }

    // Botón rojo del modo manual
    public void PulsarRojo()
    {
        SModoAuto.CambiarARojo();

        botonRojo.SetActive(false);
        botonAmarillo.SetActive(true);
        botonVerde.SetActive(false);
    }

    // Botón amarillo del modo manual
    public void PulsarAmarillo()
    {
        SModoAuto.CambiarAAmarillo();

        botonRojo.SetActive(false);
        botonAmarillo.SetActive(false);
        botonVerde.SetActive(true);
    }

    // Botón verde del modo manual
    public void PulsarVerde()
    {
        SModoAuto.CambiarAVerde();

        botonRojo.SetActive(true);
        botonAmarillo.SetActive(false);
        botonVerde.SetActive(false);
    }
}
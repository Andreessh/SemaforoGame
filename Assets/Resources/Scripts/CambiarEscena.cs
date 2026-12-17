using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    // Función para entrar al juego
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }

    // Función para volver al menú principal
    public void VolverAlInicio()
    {

        SceneManager.LoadScene("Menu");
    }
}
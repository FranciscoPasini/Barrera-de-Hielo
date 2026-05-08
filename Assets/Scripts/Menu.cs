using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Required for TextMeshPro

public class Menu : MonoBehaviour
{
    public TextMeshProUGUI splashText; // Drag your text object here

    // Array holding all the possible splash phrases
    private string[] splashPhrases = new string[]
    {
        "Si destruyen los glaciares, nos estan robando el agua y la vida.",
        "Los glaciares no se tocan, son nuestra reserva estrategica.",
        "El hielo vale mas que el oro. ¡La Ley no se negocia!",
        "Proteger el ambiente periglacial es proteger nuestro futuro."
    };

    private void Start()
    {
        SetRandomSplashText();
    }

    private void SetRandomSplashText()
    {
        // Check if the text component is assigned to avoid errors
        if (splashText != null)
        {
            // Pick a random index from 0 to the total number of phrases
            int randomIndex = Random.Range(0, splashPhrases.Length);

            // Assign the chosen phrase to the text component
            splashText.text = splashPhrases[randomIndex];
        }
    }

    public void Play()
    {
        SceneManager.LoadScene("Game");
    }

    public void Exit()
    {
        Debug.Log("Exiting Game..."); // This helps you see it works in the Editor
        Application.Quit(); // This only works in the final Built game
    }
}
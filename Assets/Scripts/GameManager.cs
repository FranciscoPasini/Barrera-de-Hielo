using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject cien;
    [SerializeField] private GameObject cincuenta;
    [SerializeField] private GameObject veinte;
    [SerializeField] private GameObject cero;

    [SerializeField] private GameObject uno;
    [SerializeField] private GameObject dos;
    [SerializeField] private GameObject tres;

    private int life = 3;
    private bool isGameOver = false; // To prevent taking damage after the game ends

    private void Start()
    {
        // Hide all panels at the start of the game
        HideAllPanels();
    }

    public void TakeDamage()
    {
        // If the game is already over, do nothing
        if (isGameOver) return;

        life--;

        // If life reaches 0 before the time is up, end the game early
        if (life <= 0)
        {
            life = 0;
            ShowFinalResult();
        }
    }

    public void Update()
    {
        if (life == 3)
        {
            uno.SetActive(true);
        }
        else if (life == 2)
        {
            uno.SetActive(false);
            dos.SetActive(true);
        }
        else if (life == 1)
        {
            dos.SetActive(false);
            tres.SetActive(true);
        }
        else if (life <= 0)
        {
            tres.SetActive(false);
        }
    }

    // We make this public so the Timer script can call it when time is up
    public void ShowFinalResult()
    {
        isGameOver = true;
        HideAllPanels();

        // Show the correct panel based on remaining life
        if (life == 3)
        {
            cien.SetActive(true);
        }
        else if (life == 2)
        {
            cincuenta.SetActive(true);
        }
        else if (life == 1)
        {
            veinte.SetActive(true);
        }
        else if (life <= 0)
        {
            cero.SetActive(true);
        }

        // Optional: Freeze the game when it ends
        Time.timeScale = 0f;
    }

    private void HideAllPanels()
    {
        cien.SetActive(false);
        cincuenta.SetActive(false);
        veinte.SetActive(false);
        cero.SetActive(false);
    }
}
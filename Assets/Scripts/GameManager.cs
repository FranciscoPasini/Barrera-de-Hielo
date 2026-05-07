using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject cien;
    [SerializeField] private GameObject cincuenta;
    [SerializeField] private GameObject veinte;
    [SerializeField] private GameObject cero;
    private int life = 3;

    private void Update()
    {
        WinCondition();
    }

    public void WinCondition()
    {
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
        else if (life == 0)
        {
            cero.SetActive(true);
        }
    }
}

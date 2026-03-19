using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void runMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void runGame()
    {
        SceneManager.LoadScene(1);
    }
}

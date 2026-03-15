using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenu : MonoBehaviour
{
    public void Quit()
    {
        Application.Quit();
    }

    public void Restart(int sceneID)
    {
        Time.timeScale =1f;
        SceneManager.LoadScene(sceneID);
    }
}

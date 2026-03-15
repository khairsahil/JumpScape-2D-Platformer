using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartEnd : MonoBehaviour
{
    public void ReatartGame(int sceneID)
    {
        Time.timeScale =1f;
        SceneManager.LoadScene(sceneID);
    }
    
}

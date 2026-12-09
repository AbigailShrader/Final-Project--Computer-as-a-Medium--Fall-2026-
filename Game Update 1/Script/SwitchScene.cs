using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchScene:MonoBehaviour
{
    public string sceneName;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void SwitchScenes()
    {
        SceneManager.LoadScene(sceneName);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public void LoadScene(string newScene){
        SceneManager.LoadScene(newScene);
    }

    public void OpenPannel(PanelConfig panel){
        panel.gameObject.SetActive(true);
    }

    public void ClosePannel(PanelConfig panel){
        panel.gameObject.SetActive(false);
    }

    public void QuitGame(){
        Application.Quit();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}

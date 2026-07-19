using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject HomeUI;
    public GameObject ChatUI;
    public GameObject ChatButton;

    public void ToggleChat()
    {
        bool open = !ChatUI.activeSelf;
        
        ChatUI.SetActive(open);
        ChatButton.SetActive(!open);
    }
}

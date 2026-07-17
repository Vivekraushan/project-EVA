using UnityEngine;
using TMPro;

public class ChatManager : MonoBehaviour
{
    public TMP_InputField messageInput;
    public void SendMessage()
    {
        string text = messageInput.text.Trim();

        if (string.IsNullOrEmpty(text))
        return;

        Debug.Log($"you: {text}");
        Debug.Log("EVA: Hello! I'm still offline");

        messageInput.text = "";
    }
}

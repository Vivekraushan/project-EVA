using UnityEngine;
using TMPro;
using System.Threading.Tasks;

public class ChatManager : MonoBehaviour
{
    public TMP_InputField messageInput;
    public Transform contentParent;
    public GameObject userBubblePrefab;
    public GameObject evaBubblePrefab;

    private EVABrain brain = new EVABrain();

    public async void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(messageInput.text))
            return;

        string userMessage = messageInput.text;

        CreateBubble(userBubblePrefab, userMessage);

        messageInput.text = "";

        string reply = await brain.GetReply(userMessage);

        CreateBubble(evaBubblePrefab, reply);
    }

    void CreateBubble(GameObject bubblePrefab, string text)
    {
        GameObject bubble = Instantiate(bubblePrefab, contentParent);

        TMP_Text bubbleText = bubble.GetComponentInChildren<TMP_Text>();
        bubbleText.text = text;
    }
}
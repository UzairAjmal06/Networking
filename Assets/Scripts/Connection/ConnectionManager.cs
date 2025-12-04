using UnityEngine;
using NativeWebSocket;
using TMPro;
using UnityEngine.UI;

public class ConnectionManager : MonoBehaviour
{
    public TMP_InputField nameInputField;
    public TMP_InputField ipInputField;
    public TMP_InputField portInputField;
    public TMP_InputField messageInputField;
    public Button sendButton;
    public Button connectButton;
    WebSocket websocket;

    // Start is called before the first frame update
    async void Start()
    {
        connectButton.onClick.AddListener(ConnectWebSocket);
    }

    private async void ConnectWebSocket()
    {
        websocket = new WebSocket($"ws://{ipInputField.text}:{portInputField.text}");

        websocket.OnOpen += () =>
        {
            Debug.Log("Connection open!");
            SendClientData(nameInputField.text);
        };

        websocket.OnError += (e) =>
        {
            Debug.Log("Error! " + e);
        };

        websocket.OnClose += (e) =>
        {
            Debug.Log("Connection closed!");
        };

        websocket.OnMessage += (bytes) =>
        {
            // Debug.Log("OnMessage!");
            Debug.Log(bytes);

            // getting the message as a string
            var message = System.Text.Encoding.UTF8.GetString(bytes);
            Debug.Log("OnMessage! " + message);
        };

        // // Keep sending messages at every 0.3s
        // InvokeRepeating("SendWebSocketMessage", 0.0f, 0.3f);

        // waiting for messages
        await websocket.Connect();
    }

    [ContextMenu("Send WebSocket Message")]
    private void SendCustomWebSocketMessage()
    {
        SendCustomWebSocketMessageAsync();
    }

    async void SendCustomWebSocketMessageAsync()
    {
        if (websocket.State == WebSocketState.Open)
        {
            // Sending plain text
            await websocket.SendText(messageInputField.text);
        }
        else
        {
            Debug.Log("WebSocket is not connected.");
        }
    }

    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        if (websocket != null)
        {
            websocket.DispatchMessageQueue();
        }
#endif
    }

    async void SendWebSocketMessage(string message)
    {
        if (websocket.State == WebSocketState.Open)
        {
            var jsonMessage = new
            {
                type = "chatMessage", // this tells the server what kind of message it is
                content = message
            };

            // Sending bytes
            await websocket.Send(new byte[] { 10, 20, 30 });

            string json = JsonUtility.ToJson(jsonMessage);
            // Sending plain text
            await websocket.SendText(json);
        }
        else
        {
            Debug.LogWarning("WebSocket is not connected.");
        }
    }

    async void SendClientData(string name)
    {
        ClientInfoMessage msg = new ClientInfoMessage
        {
            type = "clientInfo",
            id = System.Guid.NewGuid().ToString(),
            name = name
        };

        string json = JsonUtility.ToJson(msg);
        Debug.Log("Sending: " + json);

        await websocket.SendText(json);
    }

    private async void OnApplicationQuit()
    {
        await websocket.Close();
    }

}

[System.Serializable]
public class ClientInfoMessage
{
    public string type;
    public string id;
    public string name;
}


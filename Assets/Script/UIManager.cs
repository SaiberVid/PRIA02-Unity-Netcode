using Unity.Netcode; using UnityEngine; using UnityEngine.UI; using TMPro;

public class UIManager : MonoBehaviour
{
public Button hostButton;
public Button clientButton;
public TMP_Text statusText;
public TMP_Text playersText;
[SerializeField] private Button colorButton;
void Start()
{
    hostButton.onClick.AddListener(StartHost);
    clientButton.onClick.AddListener(StartClient);
    colorButton.onClick.AddListener(ChangeColor);
    NetworkManager.Singleton.OnClientConnectedCallback += UpdatePlayers;
    NetworkManager.Singleton.OnClientDisconnectCallback += UpdatePlayers;
}

void StartHost()
{
    NetworkManager.Singleton.StartHost();
    statusText.text = "Modo HOST";
}

void StartClient()
{
    NetworkManager.Singleton.StartClient();
    statusText.text = "Modo CLIENTE";
}

void UpdatePlayers(ulong id)
{
    playersText.text = "Jugadores conectados:\n";

    foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
    {
        playersText.text += "Cliente ID: " + client.ClientId + "\n";
    }
}
private void ChangeColor()
{
    var player = NetworkManager.Singleton?.LocalClient?.PlayerObject;

    if (player == null || !player.IsSpawned || !player.IsOwner)
        return;

    player.GetComponent<MovementPlayer>().ChangeColorRandomRpc();
}
}
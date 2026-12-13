using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    [SerializeField] TMP_Text ChatText;
    [SerializeField] TMP_InputField InputText;
    [SerializeField] TMP_Text PlayersText;
    [SerializeField] GameObject startButton;
    void Start()
    {
        RefreshPlayers();

        if (!PhotonNetwork.IsMasterClient)
        {
            startButton.SetActive(false);
        }

        // Si tenemos un valor guardado bajo la clave "Winner" en PlayerPrefs y el jugador es el cliente maestro
        if (PlayerPrefs.HasKey("Winner") && PhotonNetwork.IsMasterClient)
        {
            // Creando una variable temporal que almacenará el apodo del ganador.
            string winner = PlayerPrefs.GetString("Winner");
            // Llamar al método de mensaje de chat para mostrar el nombre del jugador que ganó el último partido
            photonView.RPC("ShowMessage", RpcTarget.All, "The last match was won by: " + winner);
            // Borrando todo de PlayerPrefs para que no se vuelva a repetir el mismo mensaje
            PlayerPrefs.DeleteAll();
        }
    }

    void Log (string message) //Genera mensajes en el log
    {
        //Mover el texto a la siguiente linea, para que no este junto a una palabra, en nuestro caso, log, (evita el: logHola 123)
        ChatText.text += "\n";
        //Añadiendo una mensaje
        ChatText.text += message;
    }

    [PunRPC] //lama a rpc
    public void ShowMessage(string message)
    {
        //Mover el texto a la siguiente linea, para que no este junto a una palabra, en nuestro caso, log, (evita el: logHola 123)
        ChatText.text += "\n";
        //Añadiendo una mensaje
        ChatText.text += message;
    }

    public void Send()
    {
        // Si el campo no tiene ningún texto, no hacemos nada
        if (string.IsNullOrWhiteSpace(InputText.text)) { return; }
        // Si un jugador presiona el botón Enter
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // Llamamos al método ShowMessage para todos los jugadores del servidor
            // Necesitamos generar el apodo del jugador y todo el texto que escribió en su campo de entrada
            photonView.RPC("ShowMessage", RpcTarget.All, PhotonNetwork.NickName + ": " + InputText.text);
            // Borrar el string de texto en el campo de entrada
            InputText.text = string.Empty;
        }
    }

    public override void OnPlayerLeftRoom(Photon.Realtime.Player otherPlayer)
    {
        // Mostrar un mensaje que informa que un jugador con un apodo específico ha abandonado la sala
        Log(otherPlayer.NickName + " left the room");
        RefreshPlayers();
        if (PhotonNetwork.IsMasterClient)
        {
            startButton.SetActive(true);
        }
    }
    public override void OnPlayerEnteredRoom(Photon.Realtime.Player newPlayer)
    {
        // Mostrar un mensaje que informa que un jugador con un apodo específico ha ingresado a la sala
        Log(newPlayer.NickName + " entered the room");
        RefreshPlayers();
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

     public override void OnLeftRoom()
    {
        SceneManager.LoadScene(0);
    }

    [PunRPC]
    public void ShowPlayers()
    {
        PlayersText.text = "Players: ";
        foreach (Photon.Realtime.Player otherPlayer in PhotonNetwork.PlayerList)
        {
            PlayersText.text += "\n";
            PlayersText.text += otherPlayer.NickName;
        }
    }

     void RefreshPlayers()
    {
        // La llamada sólo puede ser realizada por el Cliente Maestro (el jugador que creó el servidor)
        if (PhotonNetwork.IsMasterClient)
        {
            // Llamar al método ShowPlayers para todos los jugadores en el Lobby
            photonView.RPC("ShowPlayers", RpcTarget.All);
        }
    }

    void Update()
    {
        
    }

    public void StartGame()
    {
        PhotonNetwork.LoadLevel("Game");
    }
}

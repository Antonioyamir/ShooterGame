using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;

public class MenuManager : MonoBehaviourPunCallbacks
{
    [SerializeField] TMP_Text logText;
    [SerializeField] TMP_InputField inputField; //Para el nuevo apodo, en donde reconoce el objeto "Text InputField", en donde escribes TU.
    // Start is called before the first frame update
    void Log (string message) //Genera mensajes en el log
    {
        //Mover el texto a la siguiente linea, para que no este junto a una palabra, en nuestro caso, log, (evita el: logHola 123)
        logText.text += "\n";
        //Añadiendo una mensaje
        logText.text += message;
    }
    void Start() //daremos un nombre a nuestro jugador, y contribuiremos con códigos importantes.
    {
        // Dando a un jugador un apodo con un número aleatorio
        PhotonNetwork.NickName = "Player" + Random.Range(1, 9999);
        // Visualización del apodo en el campo de registro
        Log("Player Name: " + PhotonNetwork.NickName);
        // Configurando el juego
        PhotonNetwork.AutomaticallySyncScene = true; // Cambiar automáticamente entre ventanas
        PhotonNetwork.GameVersion = "1"; // Configuración de la versión del juego
        PhotonNetwork.ConnectUsingSettings(); // Conectarse al servidor Photon
    }

    public void CreateRoom() // crea una sala multijugador
    {
        PhotonNetwork.CreateRoom(null, new Photon.Realtime.RoomOptions { MaxPlayers = 15 }); //Crear un cuarto con max. 15 jugadores.
    }

    public void JoinRoom() // para conectarnos a la habitación creada
    {
        PhotonNetwork.JoinRandomRoom(); //te mete a una sala.
    }

    public override void OnConnectedToMaster()
    {
        Log("Connected to the server"); //Avisa si estas conectado al servidor
    }

    public override void OnJoinedRoom()
    {
        Log("Joined the lobby");
        PhotonNetwork.LoadLevel("Lobby");
    }

    public void ChangeName() //TAREA APODO CODIGO
    {
        //Leer el texto que el jugador ha escrito en el InputField
        PhotonNetwork.NickName = inputField.text;
        //Generando el nuevo apodo
        Log("New Player name: " + PhotonNetwork.NickName);
    }
    
}

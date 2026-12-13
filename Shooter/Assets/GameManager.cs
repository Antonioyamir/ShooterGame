using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks
{
    //una lista de puntos de generacion de players
    [SerializeField] List<Transform> spawns = new List<Transform>();
    //una lista de puntos de generacion de escarabajos
    [SerializeField] List<Transform> spawnsWalk = new List<Transform>();
    //una lista de puntos de generacion de torretas
    [SerializeField] List<Transform> spawnsTurret = new List<Transform>();
    // Una referencia al elemento de texto
    [SerializeField] public TMP_Text playersText;
    // Un array que almacenará a todos los jugadores 
    GameObject[] players;
    int checkPlayers = 0;
    // Una lista que almacenará los apodos de los jugadores activos.
    List<string> activePlayers = new List<string>();
    int randSpawn;   
    // Declarando una variable
    private int previousPlayerCount;
    // Start is called before the first frame update
    void Start()
    {   
        // Obtener un número aleatorio
        randSpawn = Random.Range(0, spawns.Count);
        PhotonNetwork.Instantiate("Player", spawns[randSpawn].position, spawns[randSpawn].rotation);
        Invoke("SpawnEnemy", 5f); 
        // En ella, usamos la función Photon() para obtener el número de jugadores en el servidor
        previousPlayerCount = PhotonNetwork.PlayerList.Length;  
    }

    // Update is called once per frame
    void Update()
    {
          if (PhotonNetwork.PlayerList.Length < previousPlayerCount)
        {
            ChangePlayersList();
        }
        previousPlayerCount = PhotonNetwork.PlayerList.Length;
    }

    [PunRPC]
    public void PlayerList()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
        activePlayers.Clear();
        foreach(GameObject player in players)
        {
            // If the player is alive, then
            if(player.GetComponent<PlayerController>().dead == false)
            {
                // Adding their nicknames to the activePlayers list
                activePlayers.Add(player.GetComponent<PhotonView>().Owner.NickName);
            }
        }

        playersText.text = "Players in game : " + activePlayers.Count.ToString();

        // Si solo nos queda 1 (o menos) jugadores, entonces...
        if (activePlayers.Count <= 1 && checkPlayers > 0)
        {
            PlayerPrefs.SetString("Winner", activePlayers[0]);
            // Buscar todos los enemigos del juego y almacenarlos en un array
            var enemies = GameObject.FindGameObjectsWithTag("enemy");
            // Pasando por todos los enemigos en el array
            foreach (GameObject enemy in enemies)
            {
                // Hacer 100 HP de daño a cada enemigo en el conjunto. Si tus enemigos tienen más de 100 HP, ¡tendrás que cambiar este valor en consecuencia!
                enemy.GetComponent<Enemy>().ChangeHealth(100);
            }
            Invoke("EndGame", 5f);
        }

        checkPlayers++;

    }

    public void ChangePlayersList()
    {
        photonView.RPC("PlayerList", RpcTarget.All);   
    }

    public void SpawnEnemy()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            for (int i = 0; i < spawnsWalk.Count; i++)
            {
                PhotonNetwork.Instantiate("WalkEnemy", spawnsWalk[i].position, spawnsWalk[i].rotation);
            }
            for (int i = 0; i < spawnsTurret.Count; i++)
            {
                PhotonNetwork.Instantiate("Turret", spawnsTurret[i].position, spawnsTurret[i].rotation);
            }
        }
    }    

    // Un método para el botón
    public void ExitGame()
    {
        PhotonNetwork.LeaveRoom();
    }
    // Un método Photon que se ejecuta cada vez que un jugador abandona
    public override void OnLeftRoom()
    {
        // Cargando la escena con el Menú
        SceneManager.LoadScene(0);
        // Actualizando la lista de jugadores
        ChangePlayersList();
    }

    void EndGame()
    {
        // Regresando al Lobby
        PhotonNetwork.LoadLevel("Lobby");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;

public class TextUpdate : MonoBehaviourPunCallbacks, IPunObservable
{
    [SerializeField] TMP_Text playerNickName;
    int health = 100;
    // Start is called before the first frame update
    void Start()
    {   
        if (photonView.IsMine)
        {
            playerNickName.text = photonView.Controller.NickName + "\n" + "Health: " + health.ToString();
            photonView.RPC("RotateName", RpcTarget.Others);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // recibiendo el valor de la salud (y mostrándolo)
    public void SetHealth(int newHealth)
    {    
        // actualizar el valor de salud
        health = newHealth;
        // actualizando el texto de la interfaz de usuario
        // recibir un apodo de Photon, pasar a la siguiente línea y mostrar el valor de salud
        playerNickName.text = photonView.Controller.NickName + "\n" + "Health: " + health.ToString();
    }

    [PunRPC]
    public void RotateName()
    {
        playerNickName.GetComponent<RectTransform>().localScale = new Vector3(-1, 1, 1);
    }

        public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        //Se encarga de enviar datos a los locales del jugador.
        if (stream.IsWriting)
        {
            // Enviando el valor de la variable Health a otros jugadores si tuvo algún cambio
            stream.SendNext(health);
        }
        else
        {
            // Recibiendo datos de otros jugadores y guardándolos en la variable Health
            health = (int)stream.ReceiveNext();
            // Llamando al método Replace con el nuevo valor de la variable isMale
            playerNickName.text = photonView.Controller.NickName + "\n" + "Health: " + health.ToString();   
        }
    }
}

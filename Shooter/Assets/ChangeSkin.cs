using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class ChangeSkin : MonoBehaviourPunCallbacks, IPunObservable
{
    [SerializeField] GameObject[] body;
    [SerializeField] GameObject[] head;
    [SerializeField] bool isMale;
    // Start is called before the first frame update

    private void Start()
    {
        Replace(isMale);
    }

    // Update is called once per frame
    void Update()
    {
        if (photonView.IsMine)
            {
                if (Input.GetKeyDown(KeyCode.Tab))
                {
                    isMale = !isMale;
                    Replace(isMale);
                }
            }
    }

    public void Replace(bool value)
    {
        body[0].SetActive(value);      
        head[0].SetActive(value); 
        body[1].SetActive(!value); 
        head[1].SetActive(!value); 
    }
    
    // se encarga de recibir y envíar datos, depende de IPunObservable en el public class.
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        //Se encarga de enviar datos a los locales del jugador.
        if (stream.IsWriting)
        {
            // Enviando el valor de la variable isMale a otros jugadores si tuvo algún cambio
            stream.SendNext(isMale);
        }
        else
        {
            // Recibiendo datos de otros jugadores y guardándolos en la variable isMale variable
            isMale = (bool)stream.ReceiveNext();
            // Llamando al método Replace con el nuevo valor de la variable isMale
            Replace(isMale);            
        }
    }
}

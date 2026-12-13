using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class MiniMap : MonoBehaviourPunCallbacks
{
    // Velocidad de movimiento
    [SerializeField] private float scrollSpeed = 1f;
    // Nivel mínimo de zoom
    [SerializeField] private float minValue = 10f;
    // Nivel máximo de zoom
    [SerializeField] private float maxValue = 60f;
    // Nivel actual de zoom
    private float currentValue;
    // Start is called before the first frame update
    void Start()
    {
        if (!photonView.IsMine)
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        // Comprobando los valores de desplazamiento del ratón
        float scrollDelta = Input.GetAxis("Mouse ScrollWheel");
        // Ajustando el valor de la variable de zoom dependiendo de la dirección del desplazamiento
        if (scrollDelta > 0)
        {
            currentValue += scrollSpeed;
        }
        else if (scrollDelta < 0)
        {
            currentValue -= scrollSpeed;
        }
        // Limitar el valor de desplazamiento entre los valores de zoom mínimo y máximo introducidos en el script
        // El valor de zoom actual queda "fijado" entre los valores límite, lo que significa que no podemos acercarnos y alejarnos para siempre.
        currentValue = Mathf.Clamp(currentValue, minValue, maxValue);
        gameObject.GetComponent<Camera>().orthographicSize = currentValue;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.UI;

public class Enemy : MonoBehaviourPunCallbacks
{
    [SerializeField] protected int health;
    [SerializeField] protected float attackDistance;    
    [SerializeField] protected int damage;
    [SerializeField] protected float cooldown; 
    [SerializeField] Image healthBar;
    protected GameObject player;    
    protected Animator anim;
    protected Rigidbody rb;
    protected float distance;
    protected float timer;  
    protected GameObject[] players;
    bool dead = false;
    // Start is called before the first frame update
    void Start()
    {
        player = FindObjectOfType<PlayerController>().gameObject; 
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        CheckPlayers();
    }

    private void Update()
    {
        //Declarar una variable que almacenará una distancia mínima
        //Mathf.Infinity - infinito positivo
        float closestDistance = Mathf.Infinity;
        //Pasando por la lista de jugadores
        foreach (GameObject closestPlayer in players)
        {
            //Calculando la distancia entre el enemigo y el jugador
            float checkDistance = Vector3.Distance(closestPlayer.transform.position, transform.position);
            //Si la distancia hasta este jugador es menor que la distancia hasta el jugador anterior, entonces...
            if (checkDistance < closestDistance)
            {
                //Si el jugador anterior está vivo
                if(closestPlayer.GetComponent<PlayerController>().dead == false)
                {
                    //Guardar el jugador actual como el jugador más cercano
                    player = closestPlayer;
                    //Cambiando el valor de closestDistance a la distancia a este jugador
                    closestDistance = checkDistance;
                }
            }
        }
        //Comprobando si la variable jugador tiene un jugador en ella
        //Esta comprobación nos ayudará a prevenir errores
        if (player != null)
        {
            //El resto del script no cambió con respecto a las lecciones anteriores
            distance = Vector3.Distance(transform.position, player.transform.position);
            if (!dead)
            {
                Attack();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!dead && player != null)
        {
            Move();
        }
    }

    public virtual void Move() 
    {

    }

    public virtual void Attack() 
    {

    }
    
    [PunRPC]
    public void ChangeHealth(int count)
    {
        // Restando salud
        health -= count;
        // Dividir el porcentaje de vida en 100
        float fillPercent = health / 100f;
        //El porcentaje de lleno que estara la imagen "healthbar" es igual al porcentaje de la vida.
        healthBar.fillAmount = fillPercent;
        // Si la salud llega a cero o menos, entonces...
        if(health <= 0)
        {
            // Cambiando el valor de la variable muerta, lo que significa que las llamadas a las funciones Ataque y Movimiento ya no funcionarán
            dead = true;
            // Desactivar el colisionador del enemigo
            GetComponent<Collider>().enabled = false;
            // Habilitando la animación de muerte
            anim.SetBool("Die", true);
            anim.enabled = true;
        }
    }

    void CheckPlayers()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
        Invoke("CheckPlayers", 3f);
    }

    public void GetDamage(int count)
    {
        photonView.RPC("ChangeHealth", RpcTarget.All, count);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class PlayerController : MonoBehaviourPunCallbacks
{
    public enum Weapons
    {
        None,
        Pistol,
        Rifle,
        MiniGun
    }
    Weapons weapons = Weapons.None;
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float shiftSpeed = 10f;
    [SerializeField] float jumpForce = 7f;
    [SerializeField] Animator anim;
    [SerializeField] GameObject pistol, rifle, miniGun;
    [SerializeField] Image pistolUI, rifleUI, miniGunUI, cusror; 
    // Hacemos referencia al AudioSource
    [SerializeField] AudioSource characterSounds;
    // Hacemos referencia al clip de sonido del salto
    [SerializeField] AudioClip jump;
    [SerializeField] GameObject damageUI;
    float stamina = 5f;
    private int health;
    bool isGrounded = true;
    bool isPistol, isRifle, isMiniGun;
    float currentSpeed;
    Rigidbody rb;
    Vector3 direction;
    public bool dead;
    TextUpdate textUpdate;
    GameManager gameManager;
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        gameManager.ChangePlayersList();

        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        textUpdate = GetComponent<TextUpdate>();
        currentSpeed = movementSpeed;
        health = 100;

        // Si un personaje no pertenece al jugador, entonces
        if (!photonView.IsMine)
        {
            // Encontrar la cámara en la jerarquía del jugador y desactivarla
            transform.Find("Main Camera").gameObject.SetActive(false);
            transform.Find("Canvas").gameObject.SetActive(false);
            // Deshabilitar el script PlayerController
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        direction = new Vector3(moveHorizontal, 0.0f, moveVertical);
        direction = transform.TransformDirection(direction);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
            isGrounded = false;
            // Desactivando el sonido de correr
            characterSounds.Stop();
            // Creando un AudioSource temporal para el salto
            AudioSource.PlayClipAtPoint(jump, transform.position);
            anim.SetBool("Jump", true);
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = shiftSpeed;
        }
        else
        {
            currentSpeed = movementSpeed;
        }
        
        if(Input.GetKey(KeyCode.LeftShift))
        {
            if(stamina > 0)
            {
                stamina -= Time.deltaTime;
                currentSpeed = shiftSpeed;
            }
            else
            {
                currentSpeed = movementSpeed;
            }
        }

        else if (!Input.GetKey(KeyCode.LeftShift))
        {            
            stamina += Time.deltaTime;                      
            currentSpeed = movementSpeed;
        }

        if(stamina > 5f)
        {
            stamina = 5f;
        }
        else if (stamina < 0)
        {
            stamina = 0;
        }
        
        if(direction.x != 0 || direction.z != 0)
        {
            anim.SetBool("Run", true);
            if(!characterSounds.isPlaying && isGrounded)
            {
                // Reproduciendo el sonido 
                characterSounds.Play();
            }
        }
        if(direction.x == 0 && direction.z == 0)
        {
            anim.SetBool("Run", false);
            // Desactivando el sonido si el personaje se detiene
            characterSounds.Stop();
        }

        if(Input.GetKeyDown(KeyCode.Alpha1) && isPistol)
        {
            //ChooseWeapon(Weapons.Pistol);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.Pistol);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && isRifle)
        {
            //ChooseWeapon(Weapons.Rifle); (para ver que cambiamos de arma)
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.Rifle);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3) && isMiniGun)
        {
            //ChooseWeapon(Weapons.MiniGun);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.MiniGun);
        }
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            //ChooseWeapon(Weapons.None);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.None);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(transform.position + direction * currentSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
        anim.SetBool("Jump", false);
    }

    public void GetDamage(int count)
    {
        photonView.RPC("ChangeHealth", RpcTarget.All, count);
    }
    
    [PunRPC]
    public void ChangeHealth(int count)
    {
        // restando salud
        health -= count;
        textUpdate.SetHealth(health);
        damageUI.SetActive(true);
        Invoke("RemoveDamageUI", 0.3f);
        // Si la salud llega a cero o menos, entonces...
        if (health <= 0)
        {
            dead = true;
            //Activando la animación de muerte
            anim.SetBool("Die", true);
            //Quitar el arma
            ChooseWeapon(Weapons.None);
            gameManager.ChangePlayersList();
            //Deshabilitar el script PlayerController hace que el reproductor no pueda moverse
            this.enabled = false;
            transform.Find("Main Camera").GetComponent<ThirdPersonCamera>().isSpectator = true;
            damageUI.SetActive(false);
        }
    }

    [PunRPC]
    public void ChooseWeapon(Weapons weapons)
    {
        anim.SetBool("Pistol", weapons == Weapons.Pistol);
        anim.SetBool("Assault", weapons == Weapons.Rifle);
        anim.SetBool("MiniGun", weapons == Weapons.MiniGun);
        anim.SetBool("NoWeapon", weapons == Weapons.None);
        pistol.SetActive(weapons == Weapons.Pistol);
        rifle.SetActive(weapons == Weapons.Rifle);
        miniGun.SetActive(weapons == Weapons.MiniGun);

        if(weapons != Weapons.None)
        {
            cusror.enabled = true;
        }
        else
        {
            cusror.enabled = false;
        }
    }

    void RemoveDamageUI()
    {
        damageUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
            {
                case "pistol":
                    if (!isPistol)
                    {
                        isPistol = true;
                        pistolUI.color = Color.white;
                        ChooseWeapon(Weapons.Pistol);
                    }
                    break;
                case "rifle":
                    if (!isRifle)
                    {
                        isRifle = true;
                        rifleUI.color = Color.white;
                        ChooseWeapon(Weapons.Rifle);
                    }
                    break;
                case "minigun":
                    if (!isMiniGun)
                    {
                        isMiniGun = true;
                        miniGunUI.color = Color.white;
                        ChooseWeapon(Weapons.MiniGun);
                    }
                    break;
                default:
                    break;
                }
                Destroy(other.gameObject);
    }    

}
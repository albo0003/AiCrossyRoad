using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] Manager manager;
    [SerializeField] CameraMovement cam;

    [SerializeField] Animator anim;

    RaycastHit hit;
    int layerMask = 1 << 11;
    [SerializeField] float rayMaxDistance;
    [SerializeField] LayerMask riverRayLayerMask;


    public Vector3 moveInput;

    //[SerializeField]bool isCharging;
    [SerializeField]Vector3 moveDirection;

    public bool isMoving;
    Vector3 moveToPos;
    Quaternion toRotation;
    [SerializeField] float moveSpeed;
    [SerializeField] float rotateSpeed;

    public bool isDead;

    //eagle death
    [SerializeField] GameObject eagle;
    [SerializeField] Vector3 eagleOffset;

    //score and reset
    public Vector3 startPosition;
    Quaternion startRotation;
    public float maxX;
    public Vector2 previousPos;

    //death text
    //[SerializeField] GameObject deathText;

    //sound
    [SerializeField] AudioSource jumpSound;
    [SerializeField] float minPitch;
    [SerializeField] float maxPitch;
    [SerializeField] AudioSource squishSound;
    [SerializeField] AudioSource splashSound;
    [SerializeField] AudioSource eagleSound;

    //ai
    [SerializeField] AiInputScript aiScript;
    public int[] aiDirections = new int[4];
    //public bool isPlayer1;

    public bool isPlaying;


    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        ResetPlayer();

        eagle.SetActive(false);
    }

    void Update()
    {
        if(!aiScript.gameObject.activeSelf)
            PlayerInput();
        
        Move();
    }

    public void ResetPlayer()
    {
        isPlaying = false;
        previousPos = new Vector2(transform.position.x, transform.position.z);
        transform.parent = null;
        eagle.transform.parent = transform;
        transform.position = startPosition;
        transform.rotation = startRotation;
        maxX = startPosition.x;

        isDead = false;
        isMoving = false;
        //isCharging = false;
        anim.ResetTrigger("Jump");
        anim.ResetTrigger("JumpLilliOnPad");
        anim.ResetTrigger("Charge");
        anim.ResetTrigger("DieToDrowning");
        anim.ResetTrigger("DieToCar");
        anim.Rebind();
        anim.Update(0f);

        eagle.SetActive(false);
        //deathText.GetComponent<Animator>().SetBool("IsDead", false);

        if(aiScript.gameObject.activeSelf)
            aiScript.resetGame();
        
    }

    void Move()
    {
        if(!isMoving && !isDead)
        {
            //if (!isCharging)
            //{

            if ((moveInput.x != 0 && moveInput.z == 0) || (moveInput.z != 0 && moveInput.x == 0))
            {
                //Charge move
                //isCharging = true;
                moveDirection = moveInput;

                anim.ResetTrigger("Jump");
                anim.ResetTrigger("JumpLilliOnPad");
                //anim.SetTrigger("Charge");

                Debug.DrawRay(transform.position, moveDirection * rayMaxDistance, Color.red);
                if (Physics.Raycast(transform.position, moveDirection, out hit, rayMaxDistance, layerMask))
                {
                    // something in the way, cant jump
                    // do can not jump anim
                    moveToPos = transform.position;

                    if (aiScript.gameObject.activeSelf)
                        aiScript.AiAddReward(-0.1f);
                }
                else
                {
                    //jump in the direction
                    moveToPos = transform.position + moveDirection;
                    moveToPos = new Vector3(moveToPos.x, moveToPos.y, MathF.Round(moveToPos.z));

                }
                isMoving = true;
                toRotation = Quaternion.LookRotation(-moveDirection, transform.up);
                anim.SetTrigger("Jump");
                // isCharging = false;
                moveDirection = Vector3.zero;

                //discorage from going left or right on log
                if (transform.parent != null && transform.parent.CompareTag("Log"))
                {
                    if (moveInput.z != 0)
                    {
                        aiScript.AiAddReward(-0.1f);
                    }
                }

                transform.parent = null;

                //sound
                jumpSound.pitch = UnityEngine.Random.Range(minPitch, maxPitch);
                jumpSound.Play();

                


                if (!isPlaying)
                {
                    isPlaying = true;
                    manager.StartGame();
                }
            }

            //ai directions 
            checkDirections();

        }
        else if (isMoving && !isDead)
        {
            //Move over time
            if(transform.position != moveToPos || transform.rotation != toRotation || !anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            {
                transform.position = Vector3.MoveTowards(transform.position, moveToPos, moveSpeed * Time.deltaTime);
                
                transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotateSpeed * Time.deltaTime);
            }
            else
            {
                anim.ResetTrigger("Jump");
                anim.ResetTrigger("JumpLilliOnPad");
                isMoving = false;

                //ai directions
                checkDirections();

                //tilespawner
                //manager.addOneTile(transform.position.x);

                //Score
                /*if (previousPos.x > transform.position.x && aiScript.gameObject.activeSelf)
                {
                    aiScript.AiAddReward(0.1f);
                }
                else if (previousPos.x < transform.position.x && aiScript.gameObject.activeSelf)
                {
                    aiScript.AiAddReward(-0.1f);
                }*/
                previousPos = new Vector2(transform.position.x, transform.position.z);
                if (gameObject.transform.position.x < maxX)
                {
                    maxX = gameObject.transform.position.x;
                    
                    manager.addScore(1);
                    if (aiScript.gameObject.activeSelf)
                        aiScript.AiAddReward(1);
                }
                //check if on edge
                if(gameObject.transform.position.z - startPosition.z <= -3 || gameObject.transform.position.z - startPosition.z >= 4)
                {
                    if (aiScript.gameObject.activeSelf)
                        aiScript.AiAddReward(-0.02f);
                }
                

                //check if hitting some water stuff and either die or float
                if (Physics.Raycast(transform.position, -transform.up, out hit, rayMaxDistance, riverRayLayerMask))
                {
                    if (hit.transform.gameObject.CompareTag("Water")){
                        
                        anim.SetTrigger("DieToDrowning");
                        Die();
                        transform.parent = null;

                        splashSound.Play();
                        
                    }
                    if (hit.transform.gameObject.CompareTag("Log"))
                    {
                        
                        transform.parent = hit.transform;
                    }
                    if (hit.transform.gameObject.CompareTag("LilliPad"))
                    {
                        
                        hit.transform.gameObject.GetComponent<Animator>().SetTrigger("GetJumpedOn");
                        anim.SetTrigger("JumpLilliOnPad");
                        anim.ResetTrigger("Jump");
                    }
                }
            }
        }


    }
    Vector3[] lookDirections = { new Vector3(0, 0, 1), new Vector3(0,0,-1), new Vector3(1, 0, 0), new Vector3(-1, 0, 0) };
    void checkDirections()
    {
        if(previousPos != new Vector2(transform.position.x, transform.position.z))
        {
            for (int i = 0; i < lookDirections.Length; i++)
            {
                if (Physics.Raycast(transform.position, lookDirections[i], out hit, rayMaxDistance, layerMask))
                {
                    aiDirections[i] = 0;
                }
                else
                {
                    aiDirections[i] = 1;
                }
            }
        }
    }

    void PlayerInput()
    {
        /* moveDirection = Vector3.zero;
         for (int i = 0; i < keys.Length; i++)
         {
             if (Input.GetKey(keys[i]))
             {
                 Debug.Log("pressing " + keys[i]);
                 if(i == 0 ||i == 2)
                     moveDirection.x += correspondingDirections[i];
                 else
                     moveDirection.z += correspondingDirections[i];
             }
         }*/
        moveInput = new Vector3(-Input.GetAxisRaw("Vertical"), 0, Input.GetAxisRaw("Horizontal"));
    }

    public void DieToEagle()
    {
        eagle.transform.parent = null;
        
        eagleSound.Play();

        eagle.SetActive(true);
        eagle.transform.position = transform.position + eagleOffset;
        eagle.transform.rotation = Quaternion.Euler(0, 90, 0);
        eagle.GetComponentInChildren<Animator>().SetTrigger("Fly");
        Die();
    }
    public void GetPickedUpByEagle(Transform eagleModel)
    {
        transform.parent = eagleModel;
        isPlaying = false;
    }

    void Die()
    {
        
        manager.addToDeathScore();

        if (aiScript.gameObject.activeSelf)
            aiScript.AiAddReward(-2f);

        isDead = true;
        StartCoroutine(WaitThenRestart());
        //deathText.GetComponent<Animator>().SetBool("IsDead", true);

    }

    IEnumerator WaitThenRestart()
    {
        yield return new WaitForSeconds(3);
        manager.ResetGame();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDead)
        {
            if (other.gameObject.CompareTag("Car"))
            {
                anim.SetTrigger("DieToCar");
                transform.parent = null;
                Die();
                
                squishSound.Play();
            }
            if (other.gameObject.CompareTag("Wall"))
            {
                transform.parent = null;
                anim.SetTrigger("DieToDrowning");
                Die();
                
                splashSound.Play();
            }
        }

    }
}

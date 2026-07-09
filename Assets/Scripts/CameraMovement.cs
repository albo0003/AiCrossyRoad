using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] GameObject player;

    [SerializeField] Vector3 offset;

    [SerializeField] float moveToPlayerSpeed;
    [SerializeField] float forwardSpeed;

    [SerializeField] Vector3 startPos;

    [SerializeField] float YZoomInPos;

    private void Awake()
    {
        startPos = transform.position;
    }
    private void Update()
    {
        Move();


    }

    void Move()
    {
        if (player.GetComponent<PlayerScript>().isPlaying)
        {
            Vector3 goToPos = new Vector3(player.transform.position.x + offset.x, transform.position.y, player.transform.position.z + offset.z);
            if(goToPos.z > startPos.z + 4.3f)
                goToPos.z = startPos.z + 4.3f;

            //if dead zoom in
            if (player.GetComponent<PlayerScript>().isDead)
            {
                goToPos.y = YZoomInPos;
            }
            //if it is behind the gotopos (i dont know why, but x is inverted. why do i do these things on setup)
            if(transform.position.x - goToPos.x > 0.2 || player.GetComponent<PlayerScript>().isDead)
            {
                transform.position = Vector3.Lerp(transform.position, goToPos, moveToPlayerSpeed * Time.deltaTime);
            }
            else
            {
               
                transform.position += new Vector3(-forwardSpeed * Time.deltaTime, 0, 0);
                transform.position = Vector3.Lerp(transform.position, new Vector3(transform.position.x, goToPos.y, goToPos.z), moveToPlayerSpeed * Time.deltaTime);

                if(transform.position.x <= player.transform.position.x)
                {
                    Debug.Log("died");
                    player.GetComponent<PlayerScript>().DieToEagle();
                }
            }
        }
    }

    public void ResetCamera()
    {
        transform.position = startPos;
    }
}

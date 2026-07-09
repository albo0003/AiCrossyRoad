using TMPro;
using UnityEngine;

public class Manager : MonoBehaviour
{
    //[SerializeField] GameObject playerParent;
    [SerializeField] PlayerScript playerScript;
    [SerializeField] TileSpawner tileSpawner;
    [SerializeField] CameraMovement camMovement;

    [SerializeField] GameObject scoreText;
    [SerializeField] GameObject highScoreText;
    [SerializeField] GameObject titleText;
    [SerializeField] GameObject deathText;

    [SerializeField] GameObject highScoreOutOfText;

    int score = 0;
    [SerializeField] int highScore = 0;
    [SerializeField] int deaths = 0;

    //cosmetics  -- [0] = eyes, [1] = glasses, [2] = hat, [3] = cape
    [SerializeField] GameObject[] cosmetics;
    //requirements for each cosmetics
    [SerializeField] int[] highScoreRequirements;
    

    //public bool isPlaying;

    public bool isRecordingArena = false;

    //int numberOfAisDone = 0;

    //float maxX = 12;

    private void Awake()
    {
        /* playerScripts = playerParent.GetComponentsInChildren<PlayerScript>();

         Debug.Log("Found players: " + playerScripts.Length);

         foreach (var p in playerScripts)
         {
             Debug.Log(p.name);
         }*/
        setHighScoreOutOfText(highScoreRequirements[tileSpawner.currentStage]);

        if (isRecordingArena)
        {
            foreach (TextMeshProUGUI t in highScoreText.GetComponentsInChildren<TextMeshProUGUI>())
            {
                t.text = highScore.ToString().Replace("0", "O");
            }
            deaths -= 1;
            addToDeathScore();
        }
    }
    private void Update()
    {
        if(isRecordingArena && Input.GetKeyDown(KeyCode.R))
        {
            //numberOfAisDone = playerScripts.Length;
            ResetGame();
        }
    }

    public void StartGame()
    {
        if (isRecordingArena)
        {
            //scoreText.gameObject.SetActive(true);
            titleText.gameObject.SetActive(false);
        }
    }

    public void ResetGame()
    {
        
        /*numberOfAisDone++;

        Debug.Log($"ResetGame called: {numberOfAisDone}/{playerScripts.Length}");

        if (numberOfAisDone == playerScripts.Length)
        {
            Debug.Log("ACTUALLY RESETTING");*/
            //maxX = 12;
            //numberOfAisDone = 0;
            score = 0;
            addScore(0);

            
            playerScript.ResetPlayer();

            ChangeCosmetics();
            tileSpawner.ResetTiles();
            
            // scoreText.gameObject.SetActive(false);
            if (isRecordingArena)
            {
                titleText.gameObject.SetActive(true);
            }

            

            camMovement.ResetCamera();
        //}
        
    }

    public void addScore(int points) {
        score += points;
        if (isRecordingArena)
        {
            foreach (TextMeshProUGUI t in scoreText.GetComponentsInChildren<TextMeshProUGUI>())
            {
                t.text = score.ToString().Replace("0", "O");
            }
           
        }
        if (score > highScore)
        {
           setHighScore(score);
        }

        // add 1 tile, and remove 1 behind
        tileSpawner.RemoveFirstTile();
        tileSpawner.SpawnTile();


    }
    public void setHighScore(int highscore)
    {
        highScore = highscore;
        if (isRecordingArena)
        {
            foreach (TextMeshProUGUI t in highScoreText.GetComponentsInChildren<TextMeshProUGUI>())
            {
                t.text = highScore.ToString().Replace("0", "O");
            }
        }
    }
    public void setHighScoreOutOfText(int highscore)
    {
        if (isRecordingArena)
        {
            foreach (TextMeshProUGUI t in highScoreOutOfText.GetComponentsInChildren<TextMeshProUGUI>())
            {
                t.text = highscore.ToString().Replace("0", "O");
            }
        }
    }
    /*public void addOneTile(float x)
    {
        float minX = -100000;
        foreach(PlayerScript playerScript in playerScripts)
        {
            if(playerScript.transform.position.x > minX)
            {
                minX = playerScript.transform.position.x;
            }
        }
        if(minX == x)
        {
            tileSpawner.RemoveFirstTile();
        }
        if(x < maxX)
        {
            maxX = x;
            tileSpawner.SpawnTile();
        }
    }*/

    public void addToDeathScore()
    {
        if (isRecordingArena)
        {
            deaths++;
            foreach (TextMeshProUGUI t in deathText.GetComponentsInChildren<TextMeshProUGUI>())
            {
                t.text = deaths.ToString().Replace("0", "O");
            }
        }
    }

    private void ChangeCosmetics()
    {
        if(tileSpawner.currentStage < highScoreRequirements.Length)
        {
            if (highScore >= highScoreRequirements[0])
            {
                cosmetics[0].SetActive(false);
            }
            if (highScore >= highScoreRequirements[tileSpawner.currentStage])
            {
                Debug.Log("hit a new highscore");
                cosmetics[tileSpawner.currentStage + 1].SetActive(true);

                tileSpawner.newStage();
                setHighScore(0);

                if(tileSpawner.currentStage < highScoreRequirements.Length)
                    setHighScoreOutOfText(highScoreRequirements[tileSpawner.currentStage]);
            }
        }
        
        /*for (int i = 0; i < highScoreRequirements.Length; i++)
        {
            if(highScore >= highScoreRequirements[i])
            {
                Debug.Log("hit a new highscore");
                cosmetics[i + 1].SetActive(true);
                tileSpawner.newStage();
                setHighScore(0);
                break;
            }
        }*/
        
       
    }

}

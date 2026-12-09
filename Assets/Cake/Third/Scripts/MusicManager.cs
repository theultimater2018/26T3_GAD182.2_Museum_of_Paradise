using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    [Header("Song")]
    public AudioSource song;
    public BeatMap beatMap;

    [Header("Input")]
    public KeyCode hitKey = KeyCode.Space;

    [Header("Timing Windows")]
    public float perfectWindow = 0.05f;
    public float goodWindow = 0.15f;

    [Header("Scoring")]
    public int perfectScore = 100;
    public int goodScore = 50;

    private int currentNote = 0;
    private double songStartTime;
    private bool songEnded;

    private int score;
    private int perfects;
    private int goods;
    private int misses;

    [Header("Material")]
    private Material originalMaterial;
    public Material perfectMaterial;
    public Material goodMaterial;
    public Material badMaterial;
    private Renderer circleRenderer;

    [SerializeField] private TextMeshProUGUI TextVisuals;

    void Start()
    {
        songStartTime = AudioSettings.dspTime + 1.0;
        song.PlayScheduled(songStartTime);

        circleRenderer = GetComponent<Renderer>();
        originalMaterial = circleRenderer.material;

            }

    public void Log(string message)
    {
        TextVisuals.text = message;
        Debug.Log(message);
    }

    void Update()
    {
        if (songEnded)
            return;

        double songTime = AudioSettings.dspTime - songStartTime;

        HandleMisses(songTime);
        HandleInput(songTime);

        if (!song.isPlaying &&
            AudioSettings.dspTime > songStartTime + song.clip.length)
        {
            EndSong();
        }
    }

    
    void HandleInput(double songTime)
    {
        if (!Input.GetKeyDown(hitKey))
            return;

        if (currentNote >= beatMap.noteTimes.Length)
            return;

        float noteTime = beatMap.noteTimes[currentNote];
        float difference = Mathf.Abs((float)songTime - noteTime);

        if (difference <= perfectWindow)
        {
            score += perfectScore;
            perfects++;
            circleRenderer.material = perfectMaterial;
            Invoke("ResetMaterial", 0.2f);
            
            Log("PERFECT");

            currentNote++;
        }
        else if (difference <= goodWindow)
        {
            score += goodScore;
            goods++;
            circleRenderer.material = goodMaterial;
            Invoke("ResetMaterial", 0.2f);
            Log("GOOD");

            currentNote++;
        }
    }

    void HandleMisses(double songTime)
    {
        while (currentNote < beatMap.noteTimes.Length)
        {
            float noteTime = beatMap.noteTimes[currentNote];

            if (songTime > noteTime + goodWindow)
            {
                misses++;
                circleRenderer.material = badMaterial;
                Invoke("ResetMaterial", 0.2f);
               
                Log("MISS");

                currentNote++;
            }
            else
            {
                break;
            }
        }
    }

    void ResetMaterial()
    {
        circleRenderer.material = originalMaterial;
    }


void EndSong()
    {
        songEnded = true;

        int totalNotes = beatMap.noteTimes.Length;
        int successfulHits = perfects + goods;

        float accuracy =
            ((float)successfulHits / totalNotes) * 100f;

        Log("====== RESULTS ======" +
            "Score: " + score +
            "Perfects: " + perfects +
            "Goods: "  + goods +
            "Misses: " + misses +
            "Accuracy: " + accuracy.ToString("F1") + "%");
       

        if (accuracy >= 70f)
        {
            SceneManager.LoadSceneAsync("CakeWin");
            Log("YOU WIN!");
        }
        else
        {
            SceneManager.LoadSceneAsync("CakeGameOver");
            Log("YOU LOSE!");
        }
    }


}
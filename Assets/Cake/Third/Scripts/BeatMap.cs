using UnityEngine;

[CreateAssetMenu(fileName = "BeatMap", menuName = "Rhythm Game/BeatMap")]
public class BeatMap : ScriptableObject 
{
    public float[] noteTimes;
}
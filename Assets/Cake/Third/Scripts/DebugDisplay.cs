using TMPro;
using UnityEngine;

public class DebugDisplay : MonoBehaviour
{

    public TextMeshPro TextVisuals;
    public void Log(string message)
    {
        TextVisuals.text = message;
        Debug.Log(message);
    }
}

using TMPro;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class DoomClicker : MonoBehaviour
{
    public TMP_Text ClickCounter;
    public int score = 0;

    public void clicked()
    {
        score ++;
        ClickCounter.text = $"{score}";
    }
}

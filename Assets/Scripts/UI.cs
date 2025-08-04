using System.Collections;
using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    [Header("References")]
    public CarController carController;
    
    [Header("Game Ready UI")]
    public TextMeshProUGUI readyCountText;
    
    [Header("Slow Zone UI")]
    public TextMeshProUGUI timeToSlowZone;

    private void Update()
    {
        timeToSlowZone.text =  "Exit Time: " + carController.timeToSlowZone.ToString("F2");
    }

    public void WaitPart1()
    {
        StartCoroutine(WaitPart1(2f));
    }

    private IEnumerator WaitPart1(float seconds)
    {
        yield return new WaitForSeconds(seconds);
    }

    public void ReadyCount(int count)
    {
        StartCoroutine(GameStartUI(count));
    }
    
    private IEnumerator GameStartUI(int count)
    {
        if (count > 0) readyCountText.text = count.ToString();
        else
        {
            readyCountText.text = "Start!";
            yield return new WaitForSeconds(0.5f);
            readyCountText.text = "";
        }
    }
    
}

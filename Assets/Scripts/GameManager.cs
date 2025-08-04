using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Scripts References")]
    public DiagManager diagManager;
    public CarController carController;
    public ScoreManager scoreManager;
    
    [Header("Stage Number")]
    public int stageNum;
    
    [Header("Stage Timer")]
    public float stageTime;

    public float stageDuration;

    [Header("UI")] 
    public GameObject part2Start;
    public GameObject part3Start;
    public GameObject end;
    
    private float GetStageDuration(int stage)
    {
        switch (stage)
        {
            case 1: return 90f;
            case 2: return 30f;
            case 3: return 90f;
            default: return 0f;
        }
    }

    private void Update()
    {
        stageDuration = GetStageDuration(stageNum);

        if (stageDuration > 0 && stageTime < stageDuration)
        {
            if (diagManager.isGameStart || carController.isRaceStart) stageTime += Time.deltaTime;

            if (stageTime >= stageDuration)
            {
                if (stageNum == 1)
                {
                    part2Start.SetActive(true);
                    diagManager.StopSpawning();
                }  
                else if (stageNum == 2)
                {
                    carController.RaceStop();
                    part3Start.SetActive(true);
                }
                else if (stageNum == 3)
                {
                    carController.RaceStop();
                    diagManager.StopSpawning();
                    scoreManager.TotalScore();
                    end.SetActive(true);
                }
            }
        }
    }
    
    public void NextStage()
    {
        stageTime = 0;
        stageNum++;
        
        part2Start.SetActive(false);
        part3Start.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DiagManager : MonoBehaviour
{
    [Header("Scripts References")]
    public GameManager gameManager;
    public ScoreManager scoreManager;
    
    [Header("Diags")]
    public Sprite[] diags;
    public Image selectedDiag;
    private Sprite CorrectShape { get; set; }
    public Button diagButton;
    
    [Header("Panels")]
    public Transform diagPanel1;
    public Transform diagPanel3;

    [Header("Score Factors")] 
    private float _spawnTime;
    public float reactTime;
    private int _targetCount;
    private int _nonTargetCount;
    private int _indexReactTime;

    public bool isGameStart;
    private Coroutine _spawnCoroutine;
    public void Start()
    {
        int index = Random.Range(0, diags.Length);
        CorrectShape = diags[index];
        selectedDiag.sprite = CorrectShape;
    }

    void OnDiagClicked(bool isTarget)
    {
        reactTime = Time.time - _spawnTime;
        scoreManager.SelectiveAttention(isTarget, reactTime, _indexReactTime);
    }

    public void SpawnCoroutine()
    {
        // Debug.Log("Start Spawning");
        _spawnCoroutine = StartCoroutine(SpawnShapesLoop());
    }
    
    private IEnumerator SpawnShapesLoop()
    {
        yield return new WaitForSeconds(1f);
        
        while (true)
        {
            yield return new WaitForSeconds(1f);
            
            if (!isGameStart) isGameStart = true;
            
            float randomValue = Random.value;
            Sprite selectedSprite;
            
            if (randomValue <= 0.33f)
            {
                selectedSprite = CorrectShape;
                _targetCount++;
            }
            else
            {
                Sprite other;
                do
                {
                    other = diags[Random.Range(0, diags.Length)];
                } while (other == CorrectShape);

                selectedSprite = other;
                _nonTargetCount++;
            }
            
            Button newBtn = Instantiate(diagButton, gameManager.stageNum == 1 ? diagPanel1 : diagPanel3);
            newBtn.gameObject.SetActive(true);
            newBtn.GetComponent<Image>().sprite = selectedSprite;
            
            bool isTarget = (selectedSprite == CorrectShape);
            
            _indexReactTime++;
            
            _spawnTime = Time.time;
            
            newBtn.onClick.AddListener(() => OnDiagClicked(isTarget));

            yield return new WaitForSeconds(1f);
            Destroy(newBtn.gameObject);
        }
    }

    public void StopSpawning()
    {
        // Debug.Log("Stop Spawning");
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
        isGameStart = false;
        
        double dPrime = scoreManager.ComputeDPrime(_targetCount, _nonTargetCount);
        scoreManager.DPrimeStore(gameManager.stageNum, dPrime);
    }
}

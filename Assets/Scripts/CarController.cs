using System.Collections;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Scripts References")]
    public GameManager gameManager;
    public UI ui;
    public DiagManager diagManager;
    public ScoreManager scoreManager;

    [Header("UI")]
    public GameObject racingData;

    [Header("Speed Controls")] 
    public float moveSpeed = 18f;
    public float turnSpeed;
    private const float SpeedMultiplier = 1.0005f;
    private const float MaxMoveSpeed = 25f;
    
    [Header("Game Control Flag")]
    public bool rightButtonDown;
    public bool leftButtonDown;

    [Header("Part 2 Flag")]
    public int readyCount = 3;
    public bool isRaceStart;

    [Header("Slow Zone Flag")]
    public bool isSlowZone;
    public float timeToSlowZone;
    
    public void RaceStart()
    {
        moveSpeed = 16f;
        StartCoroutine(CountdownCoroutine());
    }
    
    private IEnumerator CountdownCoroutine()
    {
        while (readyCount > 0)
        {
            ui.ReadyCount(readyCount);
            yield return new WaitForSeconds(1f);
            readyCount--;
        }

        ui.ReadyCount(0); // Start!
        racingData.SetActive(true);
        isRaceStart = true;
        if (gameManager.stageNum == 3) diagManager.SpawnCoroutine();
    }

    void Update()
    {
        if (isSlowZone) timeToSlowZone += Time.deltaTime;
        
        if (isRaceStart)
        {
            CheckGroundZone();
            
            // 이동
            transform.Translate(moveSpeed * Time.deltaTime * Vector3.forward);

            // 좌우 회전
            if (rightButtonDown || Input.GetKey(KeyCode.D))
                transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime);
            
            if (leftButtonDown || Input.GetKey(KeyCode.A))
                transform.Rotate(Vector3.up, -turnSpeed * Time.deltaTime);
            
            // 속도 증가 로직
            moveSpeed = Mathf.Min(moveSpeed * SpeedMultiplier, MaxMoveSpeed);
        }
    }
    
    public void OnRightButtonDown() => rightButtonDown = true;

    public void OnLeftButtonDown() => leftButtonDown = true;

    public void OnButtonUp()
    {
        rightButtonDown = false;
        leftButtonDown = false;
    }
    
    void CheckGroundZone()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 direction = Vector3.down;
        float sphereRadius = 0.3f;
        float maxDistance = 1f;

        Debug.DrawRay(origin, direction * maxDistance, Color.cyan);

        if (Physics.SphereCast(origin, sphereRadius, direction, out RaycastHit hit, maxDistance))
        {
            if (hit.collider.CompareTag("SlowZone"))
            {
                if (!isSlowZone)
                {
                    isSlowZone = true;
                    moveSpeed = 8;
                }
            }
            
            else if (isSlowZone)
            {
                isSlowZone = false;
                moveSpeed = 18;
            }
        }
    }

    public void RaceStop()
    {
        scoreManager.LateralDistStore(gameManager.stageNum);
        moveSpeed = 0;
        readyCount = 3;
        timeToSlowZone = 0;
        isRaceStart = false;
        racingData.SetActive(false);
    }
}
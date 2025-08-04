using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadGenerator : MonoBehaviour
{
    [Header("Scripts References")]
    public GameManager gameManager;
    public CarController carController;
    
    [Header("Road Sections")]
    // public GameObject idleSection;
    public GameObject leftSection;
    public GameObject rightSection;
    public GameObject leftCurveSection;
    public GameObject rightCurveSection;
    
    [Header("Settings")]
    private List<int> _recentRoadHistory = new List<int>();
    private const int MaxRepeatCount = 2; // 같은 도로 2번까지만 허용
    private Transform _lastGenerator;
    private Quaternion _accumulatedRotation = Quaternion.identity;
    private float _roadLength = 80f;
    private GameObject _firstRoad;

    private void Start()
    {
        // 첫 Generator 기준 잡기
        _lastGenerator = GameObject.FindWithTag("Generate").transform;
        
        _firstRoad = _lastGenerator.parent.gameObject;
        
        for (int i = 0; i < 1; i++)
        {
            GenerateRoad();
        }
    }

    private void Update()
    {
        if (carController.isRaceStart) Destroy(_firstRoad, 18f);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Generate") ||
            (gameManager.stageNum > 1 && !carController.isRaceStart)) return;

        GenerateRoad();
    }
    
    private void GenerateRoad()
    {
        int rand;
        int tryCount = 0;

        do
        {
            rand = Random.Range(0, 4); // idle Section 제외 함
            tryCount++;

            if (_recentRoadHistory.Count >= MaxRepeatCount)
            {
                bool isRepeating = true;
                for (int i = 1; i < MaxRepeatCount; i++)
                {
                    if (_recentRoadHistory[_recentRoadHistory.Count - i] != rand)
                    {
                        isRepeating = false;
                        break;
                    }
                }

                if (isRepeating) continue;
            }
            break;
        } while (tryCount < 10);

        // 선택된 도로 기록 (3회 중복 방지)
        _recentRoadHistory.Add(rand);
        if (_recentRoadHistory.Count > MaxRepeatCount)
        {
            _recentRoadHistory.RemoveAt(0);
        }

        GameObject selected = rand switch
        {
            0 => leftSection,
            1 => rightSection,
            2 => leftCurveSection,
            3 => rightCurveSection,
            _ => leftCurveSection,
        };

        // === 생성 위치 계산 ===
        Vector3 spawnPosition = _lastGenerator.position + (_accumulatedRotation * Vector3.forward * _roadLength);

        GameObject newSection = Instantiate(selected, spawnPosition, _accumulatedRotation);
        StartCoroutine(DestroyIfRacing(newSection, 18f));

        // === 다음 Generator 위치 갱신 ===
        Transform newGen = newSection.transform.Find("Generator");
        if (newGen != null) _lastGenerator = newGen;
        else Debug.LogWarning("Generator를 새 도로에서 찾을 수 없습니다.");

        // === 도로 길이 설정 ===
        _roadLength = (selected == leftSection || selected == rightSection) ? 60f : 80f;

        // === 회전 누적 ===
        if (selected == leftSection) _accumulatedRotation *= Quaternion.Euler(0, -90, 0);
        else if (selected == rightSection) _accumulatedRotation *= Quaternion.Euler(0, 90, 0);
    }
    
    private IEnumerator DestroyIfRacing(GameObject road, float delay)
    {
        float timer = 0f;

        while (timer < delay)
        {
            if (!carController.isRaceStart)
            {
                yield return null;
                continue;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        Destroy(road);
    }
}

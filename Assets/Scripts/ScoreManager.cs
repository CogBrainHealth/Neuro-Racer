using UnityEngine;
using TMPro;
using UnityEngine.Splines;
using MathNet.Numerics.Distributions;
using Unity.Mathematics;

public class ScoreManager : MonoBehaviour
{
    [Header("Script References")]
    public GameManager gameManager;
    public CarController carController;

    [Header("Diag Score Factors")] 
    // private float[] _reactTimes = new float[45];
    private float _hitCount;
    private float _falseAlarmCount;
    public double dPrime1;
    public double dPrime3;
    
    [Header("Centering Score Factors")] 
    public SplineContainer currentSpline;
    private float _totalLateralDistance;
    private int _sampleCount;
    public float avgLateralDistance2;
    public float avgLateralDistance3;
    
    [Header("Score Texts")] 
    public TextMeshProUGUI score;

    public void Update()
    {
        // == 중심과의 거리 측정 ==
        float3 carWorldPos = carController.transform.position;
        float3 carLocalPos = currentSpline.transform.InverseTransformPoint(carWorldPos);
        float3 localNearest; float t;

        SplineUtility.GetNearestPoint(currentSpline.Spline, carLocalPos, out localNearest, out t);

        // local -> world
        Vector3 worldNearest = currentSpline.transform.TransformPoint(localNearest);

        float lateralDist = math.distance(
            new float2(carWorldPos.x, carWorldPos.z),
            new float2(worldNearest.x, worldNearest.z)
        );
        
        _totalLateralDistance += lateralDist;
        _sampleCount++;
    }
    
    public void SetSpline(SplineContainer spline) => currentSpline = spline;

    public void LateralDistStore(int stageNum)
    {
        if (_sampleCount == 0) return;
        
        float avg = _totalLateralDistance / _sampleCount;
        
        switch (stageNum)
        {
            case 2: avgLateralDistance2 = avg; break;
            case 3: avgLateralDistance3 = avg; break;
        }
        
        // reset
        _totalLateralDistance = 0;
        _sampleCount = 0;
    }
    
    public void SelectiveAttention(bool correct, float reactTime, int index)
    {
        Debug.Log(correct ? "정답" : "오답");
        
        if (correct) _hitCount++;
        else _falseAlarmCount++;
        
        // _reactTimes[index] = reactTime;
    }

    public double ComputeDPrime(int target, int nonTarget)
    {
        double hitRate = ClampProbability((double)_hitCount / target);
        double falseAlarmRate = ClampProbability((double)_falseAlarmCount / nonTarget);
        
        double zHit = Normal.InvCDF(0, 1, hitRate);
        double zFalseAlarm = Normal.InvCDF(0, 1, falseAlarmRate);

        double dPrime = zHit - zFalseAlarm;
        return dPrime;
    }
    
    private double ClampProbability(double p)
    {
        const double epsilon = 1e-5;
        if (p <= 0) return epsilon;
        if (p >= 1) return 1 - epsilon;
        return p;
    }

    public void DPrimeStore(int stageNum, double dPrime)
    {
        if (stageNum == 1) dPrime1 = dPrime;
        else if (stageNum == 3) dPrime3 = dPrime;
    }

    public void TotalScore()
    {
        if (dPrime1 == 0 || avgLateralDistance2 == 0) return;
        
        // === Multitasking Cost & Score ===
        double multitaskingCost = ((dPrime3 - dPrime1) / dPrime1) * 100;
        double multitaskingScore = 100 - Mathf.Abs((float)multitaskingCost);

        // === Driving Cost & Score ===
        double drivingCost = ((avgLateralDistance3 - avgLateralDistance2) / avgLateralDistance2) * 100;
        double drivingScore = 100 - Mathf.Abs((float)drivingCost);

        // === Final Score ===
        double finalScore = (multitaskingScore + drivingScore) / 2;

        score.text = 
            "Multitasking Score: " + multitaskingScore.ToString("F2") + "\n" +
            "Driving Score: " + drivingScore.ToString("F2") + "\n" +
            "Final Score: " + finalScore.ToString("F2");
    }
}

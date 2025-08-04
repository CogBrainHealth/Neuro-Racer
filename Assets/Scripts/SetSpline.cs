using UnityEngine;
using UnityEngine.Splines;

public class SetSpline : MonoBehaviour
{
    public SplineContainer splineContainer;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // 차가 진입했을 때만 ScoreManager에 Spline 전달
        ScoreManager scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager != null)
        {
            scoreManager.SetSpline(splineContainer);
        }
    }
}

using UnityEngine;
using UnityEngine.Splines;

public class EdgeGenerator : MonoBehaviour
{
    public SplineContainer splineContainer;
    public GameObject edgePrefab; // 생성할 오브젝트 (Collider/Trigger 포함)
    public float interval = 1f;   // 간격
    public string objectTag = "TrackEdge";

    public void Start()
    {
        if (splineContainer == null || edgePrefab == null)
            return;

        Spline spline = splineContainer.Spline;
        float totalLength = SplineUtility.CalculateLength(spline, 10);
        int count = Mathf.CeilToInt(totalLength / interval);

        for (int i = 0; i <= count; i++)
        {
            float t = i / (float)count;
            Vector3 localPos = spline.EvaluatePosition(t);
            Vector3 localTangent = ((Vector3)spline.EvaluateTangent(t)).normalized;

            Vector3 worldPos = splineContainer.transform.TransformPoint(localPos);
            Vector3 worldTangent = splineContainer.transform.TransformDirection(localTangent);

            GameObject go = Instantiate(edgePrefab, worldPos, Quaternion.LookRotation(worldTangent));
            go.transform.SetParent(this.transform, true);

            if (!string.IsNullOrEmpty(objectTag))
                go.tag = objectTag;
        }
    }
}
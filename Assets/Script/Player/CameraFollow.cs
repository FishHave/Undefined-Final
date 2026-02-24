
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Tooltip("跟随对象")]
    public Transform target;

    [Tooltip("平滑跟随速度")] public float smoothSpeed = 0.125f;
    
    [Tooltip("偏移")]
    public Vector2 offset;

    private void LateUpdate()
    {
        if (!target) return;

        Vector2 expectedPos = ExpectedPos();

        Vector2 currentPos = PresentPos(expectedPos);

        Vector3 pos = currentPos;
        pos.z = -10;
        transform.position = pos;

    }

    
    private Vector2 PresentPos(Vector2 targetPos)
    {
        return Vector2.Lerp(transform.position, targetPos, smoothSpeed);
    }
    

    private Vector2 ExpectedPos()
    {
        return (Vector2)target.position + offset;
    }
}

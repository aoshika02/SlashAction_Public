using UnityEngine;

public class AngleManager : SingletonMonoBehaviour<AngleManager>
{
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
    }
    public bool IsWithinAngle(Vector2 target, Vector2 input, float angleThreshold, float lengthThreshold)
    {
        if (input == Vector2.zero) return false;
        if (input.magnitude < lengthThreshold) return false;
        var angle = AngleNormalise(target, input);
        return angle < angleThreshold;
    }
    private float AngleNormalise(Vector2 target, Vector2 input)
    {
        float angle = Vector2.Angle(target, input);
        return Mathf.Min(angle, 180f - angle);
    }
}

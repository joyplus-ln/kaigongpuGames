// Screw Puzzle · 木板拆螺丝 · PlankBehavior.OnHoleUnscrewed
// 还剩两个及以上活动固定点时保持运动学刚体，其余情况切换为动态刚体。
public void OnHoleUnscrewed()
{
    int counter = 0;
    for (int i = 0; i < holes.Count; i++)
    {
        PlankHoleBehavior plankHole = holes[i];

        if (plankHole.IsActive)
        {
            counter++;
        }
    }

    Rigidbody.bodyType = counter > 1 ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;

    Tween.NextFrame(OnHoleUnscrewedNextFrame);
}

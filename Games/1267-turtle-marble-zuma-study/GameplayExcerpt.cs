// Zumar Deluxe · 乌龟祖玛 · BallShooter.Shoot
// 旋转炮台朝指针方向发射，平移炮台则移动到指针横坐标后向上发射。
private void Shoot(Vector3 touchPoint)
{
	if (!(slots[0].sphere == null) && GameState.IsNormal())
	{
		flyingBall = slots[0].sphere;
		if (type == Type.Rotate)
		{
			currentDirection = (touchPoint - base.transform.parent.position).normalized;
			flyingBall.flyingDirection = currentDirection;
			base.transform.parent.rotation = Quaternion.FromToRotation(Vector3.up, currentDirection);
		}
		else
		{
			base.transform.parent.SetX(touchPoint.x);
			flyingBall.flyingDirection = Vector3.up;
		}
		flyingBall.Fly();
		slots[0].sphere = null;
		ReplaceBall();
		MainController.instance.OnCannonShoot();
		Sound.instance.Play(Sound.Others.Shoot);
	}
}

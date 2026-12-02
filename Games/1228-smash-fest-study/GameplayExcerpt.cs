// Smash Fest · 打罐子小小破坏力 · Cannon.TryShoot
// 弹道求解失败时沿炮口到目标的方向使用默认球速。
public bool TryShoot(out Ball ball)
{
	ball = null;
	LookAtTarget();
	if (!TryGetTarget(out Vector3 target))
	{
		return false;
	}

	ball = GetBallFromPool();
	if (ball == null)
	{
		return false;
	}

	Transform spawn = spawnTransform != null ? spawnTransform : transform;
	ball.gameObject.SetActive(true);
	ball.transform.position = spawn.position;
	ball.transform.rotation = spawn.rotation;

	Vector3 toTarget = target - spawn.position;
	Vector3 velocity;
	if (!TryCalculateBallisticVelocity(spawn.position, target, BallSpeed, out velocity))
	{
		velocity = toTarget.normalized * BallSpeed;
	}

	ball.SetMass(BallMass);
	ball.Shoot(velocity, BallSpeed);

	if (shootParticle != null)
	{
		shootParticle.Play();
	}
	if (animator != null)
	{
		animator.SetTrigger("Shoot");
	}
	return true;
}

// Puppet Climb 3D · 攀岩我最溜 · PuppetController.AddForce
// 水平发力分量限制在正负 0.3 内，方向和幅度还用于计算接下来的旋转速度。
private void AddForce(Vector3 forceDirection, float force, float ratio = 1f)
{
	_rHand.mass = 1;
	_lHand.mass = 1;
	_rFoot.mass = 1;
	_lFoot.mass = 1;
	foreach (Muscle m in puppetMaster.muscles)
	{
		m.rigidbody.linearVelocity = Vector3.zero;
		m.rigidbody.angularVelocity = Vector3.zero;
		if (m.props.group == Muscle.Group.Hips)
		{
			var position = m.rigidbody.position;
			if (Mathf.Abs(forceDirection.x) > 0.3f)
			{
				forceDirection.x = Mathf.Sign(forceDirection.x) * 0.3f;
			}

			m.rigidbody.AddForceAtPosition(forceDirection * force, m.rigidbody.worldCenterOfMass, _forceMode);
		}
		/*if (m.props.group == Muscle.Group.Hips)
			m.rigidbody.AddTorque(0f, 0f, Random.Range(-130f, 130f));*/
	}

	_lastAngularVelocity = new Vector3(0f, 0f,
		-Mathf.Sign(forceDirection.x) * Mathf.Lerp(_angularVelocityMinMax.x, _angularVelocityMinMax.y,
			Mathf.Abs(forceDirection.x)));
}

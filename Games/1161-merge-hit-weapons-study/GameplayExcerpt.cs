// Alloyline Workshop · 见缝插针 · ShootWeapon.OnCollisionEnter2D
// 命中旋转目标才扣血，撞到已投出的道具会弹开并关闭碰撞体。
private void OnCollisionEnter2D(Collision2D collision)
{
	if (isActive)
	{
		isActive = false;
		if (collision.collider.tag == "Target")
		{
			rb.linearVelocity = new Vector2(0f, 0f);
			rb.bodyType = RigidbodyType2D.Kinematic;
			base.transform.SetParent(collision.collider.transform);
			ShootManager._instance.DealDamage();
			particle.SetActive(value: true);
		}
		else if (collision.collider.tag == "Weapon")
		{
			rb.linearVelocity = new Vector2(UnityEngine.Random.Range(-2, 2), -4.5f);
			rb.freezeRotation = false;
			rb.AddTorque(UnityEngine.Random.Range(-90f, 90f));
			GetComponent<BoxCollider2D>().enabled = false;
		}
		else if (collision.collider.tag == "Obstacle")
		{
			rb.linearVelocity = new Vector2(0f, 0f);
			rb.bodyType = RigidbodyType2D.Kinematic;
			base.transform.SetParent(collision.collider.transform);
		}
	}
}

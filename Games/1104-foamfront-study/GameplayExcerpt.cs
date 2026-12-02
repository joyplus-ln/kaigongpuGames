// Foamfront · 泡泡射击 · ProjectileBehaviour.OnTriggerEnter
// 玩家发射的弹体遇到玩家自身会提前结束处理，其他碰撞在分发后生成溅射并禁用弹体。
private void OnTriggerEnter(Collider other)
{
    if (other.gameObject.layer == PhysicsHelper.LAYER_INTERACTABLE || other.gameObject.layer == PhysicsHelper.LAYER_ENEMY)
    {
        // prevent player to shoot itself
        if (isPlayerShooting && other.CompareTag(PhysicsHelper.TAG_PLAYER))
            return;

        IHittable hittable = other.gameObject.GetComponent<IHittable>();
        if (hittable != null)
        {
            if (hittable.IsHittableObjectActive)
                hittable.OnObjectHitted(transform.forward, transform.position, bulletData);
        }
    }

    SpawnSplash();

    DisableProjectile();
}

// Pixel Shooter 3D Jam · 彩色像素消除 · PigController.HandleShooting
// 锁定目标后先标记方块已被预占，避免其他小猪重复攻击同一方块。
void HandleShooting()
{
    Vector3 rayOrigin = transform.position + transform.forward * 0.8f;

    if (Time.time - lastFireTime > fireRate && ammo > 0)
    {
        RaycastHit hit;
        if (Physics.SphereCast(rayOrigin, 0.4f, transform.forward, out hit, 20f))
        {
            BlockController block = hit.collider.GetComponentInParent<BlockController>();
            if (block != null && block.colorCode == this.colorCode && !block.isReserved)
            {
                block.isReserved = true;
                ammo--;
                lastFireTime = Time.time;

                GameObject b = Instantiate(GameManager.Instance.bulletPrefab, transform.position, Quaternion.identity);

                Renderer bulletRenderer = b.GetComponentInChildren<Renderer>();
                if (bulletRenderer != null && meshRenderer != null)
                {
                    bulletRenderer.material.color = meshRenderer.material.color;
                }

                // --- SOUND INTEGRATION ---
                if (SoundManager.Instance) SoundManager.Instance.PlayShoot();

                BulletController bullet = b.GetComponent<BulletController>();
                if (bullet != null) bullet.Initialize(block.transform, colorCode);

                if (ammo <= 0)
                {
                    GameManager.Instance.ReturnTray(transform.position);
                    StartCoroutine(PopAndDestroy());
                }
            }
        }
    }
}

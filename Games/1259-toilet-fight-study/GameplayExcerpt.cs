// 电视人塔防监控人 · Toilet Fight: Police vs Zombie · LevelManager.StartPoolingObjects
// 后续生成点须与上一个单位拉开间距。部署后先撤销授权，触到其他非地面的碰撞区域才重新授权。
void StartPoolingObjects()
{
    Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
    Collider2D colliderHit = Physics2D.OverlapPoint(mousePosition);
    if (colliderHit != null)
    {
        if (colliderHit.tag == CurrentMode)
        {
            if (AutorizatedSpawn == true)
            {
                Whoosh.Play();
                if (OldObject != null && Vector2.Distance(OldObject.position, mousePosition) > DistanceBtw)
                {
                    GameObject newSprite = Instantiate(PooledObjects, mousePosition, PooledObjects.transform.rotation);
                    newSprite.transform.SetParent(GameObject.Find(SpawnLocation).transform);
                    OldObject = newSprite.transform;
                    TotalRound -= 1 * CurrentFactor;
                    CurrentFactor -= 1;
                    AutorizatedSpawn = false;
                }
                if (OldObject == null && SpawnAuto == false)
                {
                    GameObject newSprite = Instantiate(PooledObjects, mousePosition, PooledObjects.transform.rotation);
                    newSprite.transform.SetParent(GameObject.Find(SpawnLocation).transform);
                    OldObject = newSprite.transform;
                    TotalRound -= 1 * CurrentFactor;
                    CurrentFactor -= 1;
                    AutorizatedSpawn = false;
                    SpawnAuto = true;
                }
            }
        }
        else if (colliderHit.tag == CurrentMode)
        {
            if (AutorizatedSpawn == true)
            {
                Whoosh.Play();
                if (OldObject != null && Vector2.Distance(OldObject.position, mousePosition) > DistanceBtw)
                {
                    GameObject newSprite = Instantiate(PooledObjects, mousePosition, PooledObjects.transform.rotation);
                    newSprite.transform.SetParent(GameObject.Find(SpawnLocation).transform);
                    OldObject = newSprite.transform;
                    TotalRound -= 1 * CurrentFactor;
                    CurrentFactor -= 1;
                    AutorizatedSpawn = false;
                }
                if (OldObject == null && SpawnAuto == false)
                {
                    GameObject newSprite = Instantiate(PooledObjects, mousePosition, PooledObjects.transform.rotation);
                    newSprite.transform.SetParent(GameObject.Find(SpawnLocation).transform);
                    OldObject = newSprite.transform;
                    TotalRound -= 1 * CurrentFactor;
                    CurrentFactor -= 1;
                    AutorizatedSpawn = false;
                    SpawnAuto = true;
                }
            }
        }
        else if (colliderHit != null && colliderHit.tag != "Ground")
        {
            AutorizatedSpawn = true;
        }
    }
}

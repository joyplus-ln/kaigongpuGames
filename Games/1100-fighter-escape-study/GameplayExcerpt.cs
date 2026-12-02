// Fighter Escape · 俯视角生存 · BoltSHooter.Update
// 有敌人时按帧移动并根据方位旋转弹体，无敌人时进入备用位置逻辑，清场信号可销毁弹体。
void Update()
{
    CheckDestroy();
    if(EnemyDispo == true)
    {
       transform.position = Vector2.MoveTowards(this.transform.position, GameObject.FindGameObjectWithTag("Enemy").transform.position, 10f * Time.deltaTime);
       Vector2 direction = GameObject.FindGameObjectWithTag("Enemy").transform.position - transform.position;
       float Angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
       this.gameObject.GetComponent<Rigidbody2D>().rotation = Angle;
    }
    if(EnemyDispo == false)
    {
        if(CheckingList == true)
        {
            SpawenPoint = Random.Range(1, 16);
            CheckingList = false;
        }
        CheckPlaceSpawening();
    }
    if (UImanager.GetComponent<UIManager>().DestroyEnemys == true)
    {
        Destroy(this.gameObject);
    }
}

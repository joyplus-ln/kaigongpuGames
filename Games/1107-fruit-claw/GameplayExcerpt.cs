// Fruit Claw · 水果抓爪 · CircleObject.SpawnNewCircle
// 关闭旧对象间的碰撞后重置引用，新水果启用动态刚体，并用前后两种类型编号的和计分。
public IEnumerator SpawnNewCircle(CircleObject col)
{
    int t = typeID + 1;
    tween = col.transform.DOMove(transform.position, 0.2f);
    tween.OnComplete(() =>
    {
        RandomYaySFX(TypeID);
        col.RandomYaySFX(TypeID);
        EndlessLevel.Instance.RemoveCircle(col);
        EndlessLevel.Instance.RemoveCircle(this);
        tween?.Kill();
    });
    Physics2D.IgnoreCollision(_collider, col._collider);
    yield return new WaitForSeconds(0.01f);
    col.GetComponent<CircleObject>().contactCircle = contactCircle = null;
    CirclePool.instance.pool.DeSpawnNonGravity(col.GetComponent<CircleObject>());
    CirclePool.instance.pool.DeSpawnNonGravity(this);

    if (typeID > 10) yield return null;

    var c = CirclePool.instance.pool.SpawnNonGravityNext();
    c.SetTypeID(t);
    c.transform.localScale = Vector3.zero;
    c.SpawnCircle(t);

    c._collider.radius = c.circleType.Radius;

   // PlayMergeVFX(c);//play spawn particles
    c.RandomMergeSFX();

    c.transform.SetPositionAndRotation(col.transform.position, Quaternion.identity);
    c.rigdBody.bodyType = RigidbodyType2D.Dynamic;
    c.ClaimPosition();
    PlayMergeVFX(c);
    //PopAroundCircle();
    IngameController.instance.AddScore(typeID + c.typeID);
    EndlessLevel.Instance.FindLargestType(typeID + 1);
}

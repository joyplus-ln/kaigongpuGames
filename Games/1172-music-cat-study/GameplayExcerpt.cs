// Music Cat! Piano Tiles Game 3D · 律动小猫 · PointsController.OnBlockHited
// 偏差不超过阈值时判为完美，超过阈值的命中按良好计分。
private void OnBlockHited(Vector3 playerPosition, Vector3 blockCenter)
{
    var offset = Mathf.Abs(blockCenter.x - playerPosition.x);

    if (offset <= _offsetForPerfect)
        AccruePoints(HitType.Perfect);
    else
        AccruePoints(HitType.Good);

    _hitEffect.transform.position = new Vector3(blockCenter.x, 0.2f, playerPosition.z);

    _hitEffect.Play();
}

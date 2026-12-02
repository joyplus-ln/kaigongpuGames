// Orbit Sum · 轨道合数 · CubeObject.TryMerge
// 两块须同级且各自满半秒冷却，通常保留位置较高的一块，合并后重置冷却。
private void TryMerge(CubeObject otherCube) {
    if (otherCube.CubeData.Id != CubeData.Id) return;
    if (mergeTimer < 0.5f || otherCube.mergeTimer < 0.5f) return;
    var cubes = DataCollection._instance.CubeDatas;
    if (CubeData.Id + 1 >= cubes.Length) return;

    mergeTimer = 0f;
    otherCube.mergeTimer = 0f;

    CubeObject toDestroy, toUpgrade;
    if (otherCube.transform.position.y > transform.position.y) {
        toDestroy = this;
        toUpgrade = otherCube;
    } else {
        toDestroy = otherCube;
        toUpgrade = this;
    }

    GameManager._instance.GetLevel().MergeCubes(toUpgrade, toDestroy, cubes[CubeData.Id + 1].Value);

    Destroy(toDestroy.gameObject);

    toUpgrade.MergeUpgrade(1);
}

// Ribbon Release · 彩带切割 · AimCursor.TryCut
// 只有竖向、斜向和横向标签会切割成功，成功后等待 2.5 秒再检查关卡目标。
void TryCut(RaycastHit hit)
{
    if (hit.collider.tag.Equals("Vertical") || hit.collider.tag.Equals("Diagonal"))
    {
        Color mycolor = hit.collider.GetComponent<MeshRenderer>().material.color;
        BandManager.instance.SpawnVerticalRubberband(hit.point, mycolor);
        BandManager.instance.bands.Remove(hit.collider.gameObject);
        hit.collider.gameObject.SetActive(false);
        LevelManager.instance.Invoke("checkForLevelComplete", 2.5f);
    }
    else if (hit.collider.tag.Equals("Horizontal"))
    {
        Color mycolor = hit.collider.GetComponent<MeshRenderer>().material.color;
        BandManager.instance.SpawnHorizontalRubberband(hit.point, mycolor);
        BandManager.instance.bands.Remove(hit.collider.gameObject);
        hit.collider.gameObject.SetActive(false);
        LevelManager.instance.Invoke("checkForLevelComplete", 2.5f);
    }
}

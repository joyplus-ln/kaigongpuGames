// Tile Hollow · 叠层三消 · ExtolToll.RepelKnit
// 每种达到三张的图案先从占用数扣去三格，剩余占用少于七格就允许继续。
bool RepelKnit()
{
    bool haveSame = false;
    Dictionary<string, int> sameDic = new Dictionary<string, int>();
    foreach (GameObject tile in CooperWordLend)
    {
        string img = tile.GetComponent<WordClan>().Halt.img_name;
        if (sameDic.ContainsKey(img))
        {
            sameDic[img] += 1;
        }
        else
        {
            sameDic.Add(img, 1);
        }
    }
    int allCount = CooperWordLend.Count;
    foreach (int count in sameDic.Values)
    {
        if (count >= 3)
        {
            allCount -= 3;
        }
    }
    if (allCount < 7)
    {
        haveSame = true;
    }
    return haveSame;
}

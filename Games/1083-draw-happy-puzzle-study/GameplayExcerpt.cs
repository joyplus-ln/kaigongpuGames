// 画画解谜 · DrawHappyPuzzle · GameManager.CheckResult
// 特定关卡向候选表补入可接受的图形，识别结果命中其中任意一个即可通过。
public bool CheckResult(string _name)
{
    bool _check = false;

    if (levelIndex == 4)
        parternCheckList.Add("PatternRight");
    if (levelIndex == 7)
        parternCheckList.Add("PatternVertical");
    if(levelIndex == 13)
        parternCheckList.Add("PatternUp");
    if (levelIndex == 18)
        parternCheckList.Add("PatternDiagLeft");
    if (levelIndex == 19)
        parternCheckList.Add("PatternVertical");
    if (levelIndex == 21)
        parternCheckList.Add("PatternVertical");
    if (levelIndex == 22)
    {
        parternCheckList.Add("PatternHorizontal");

    }     
    if (levelIndex == 30)
        parternCheckList.Add("PatternV");
    if (levelIndex == 32)
        parternCheckList.Add("PatternVertical");
    if (levelIndex == 33)
        parternCheckList.Add("PatternUp");
    if (levelIndex == 34)
        parternCheckList.Add("PatternVertical");
    if (levelIndex == 35)
    {
        parternCheckList.Add("PatternDiagRight");
        parternCheckList.Add("PatternVertical");
    }

    if (levelIndex == 38)
        parternCheckList.Add("PatternHorizontal");
    if (levelIndex == 47)
        parternCheckList.Add("PatternVertical");


    for (int i = 0; i < parternCheckList.Count; i++)
    {
        if (_name == parternCheckList[i])
        {
            _check = true;
            break;
        }

    }        

    return _check;
}

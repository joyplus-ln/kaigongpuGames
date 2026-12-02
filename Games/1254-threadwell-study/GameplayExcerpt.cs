// Threadwell Studio · 打螺丝 · Screw.MouseDown
// 暂存孔也满时触发重试流程，停止为当前螺丝寻找落点。
public void MouseDown()
{
    if (isMoving || !FindFirstObjectByType<GameManager>().PlayActive)
        return;

    Vibration.Vibrate(50);
    AudioManager.Instance.Play("Tap");

    foreach (ScrewBox screwBox in FindObjectsByType<ScrewBox>(FindObjectsSortMode.None))
    {
        if(!screwBox.holesFilled && screwBox.color == color)
        {
            Transform targetTra = screwBox.GetHoleTarget();
            MoveScrewToTargetPos(targetTra, screwBox);
            color = Color.black;
            break;
        }
    }

    if(isMoving == false) // No Screw Box Found
    {
        ExtraScrewPanel extraScrewPanel = FindFirstObjectByType<ExtraScrewPanel>();

        if (extraScrewPanel.holesFilled)
        {
            FindFirstObjectByType<GameManager>().Retry();
            return;
        }

        Transform targetTra = extraScrewPanel.GetHoleTarget(this);
        MoveScrewToTargetPos(targetTra, null);
    }
}

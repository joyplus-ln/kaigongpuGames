// 糖果钢琴黑白块 · Sugar Keys Workshop · Node.CheckPos
// 音符越过纵坐标阈值后只结算一次，已点击音符和未点中的炸弹都报完成。
void CheckPos()
{
    if (isBomb && !isClicked && !isChecked && transform.position.y < -150f)
    {
        if (OnLeave != null)
        {
            OnLeave(this, true);
            isChecked = true;

            return;
        }
    }
    else if (isClicked && !isChecked && transform.position.y < -150f)
    {
        if (OnLeave != null)
        {
            OnLeave(this, true);
            isChecked = true;
            return;
        }

    }
    else if (OnLeave != null && !isClicked && !isChecked && transform.position.y < -150f)
    {
        OnLeave(this, false);
        isChecked = true;
    }
}

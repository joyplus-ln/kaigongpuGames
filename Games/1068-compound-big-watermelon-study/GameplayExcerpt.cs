// 合成大西瓜 Demo · 水果合成 · Fruit.OnCollisionEnter2D
// 碰撞双方必须是同类水果，已经达到最大等级的大西瓜跳过合成。
private void OnCollisionEnter2D(Collision2D collision)
{
    // 不是大西瓜，则合成
    if (this.FruitType != FruitSeriesType.BigWatermelon)
    {
        // 判断与之相碰的也是水果
        Fruit otherRuit = collision.gameObject.GetComponent<Fruit>();
        if (otherRuit != null)
        {
            // 水果类型相同，才触发合成新瓜
            if (otherRuit.FruitType == this.FruitType)
            {
                if (m_OnCompoundAction != null)
                {
                    m_OnCompoundAction.Invoke(collision, this);
                }

            }
        }
    }
}

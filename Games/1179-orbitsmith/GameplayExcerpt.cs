// Orbitsmith · 轨道工坊 · Block.HitByBall
// 每击破一块会增加总破坏计数，并向所有破块类型的任务各记一次进度。
public void HitByBall(float scaleDif) {
    SetFontSize();

    if (hp <= 0) {
        gm.blocks.Remove(gameObject);

        LevelBar._instance.destroyedBlocks++;


        foreach(Level l in Statistics._instance.levels) {
            if (l.type == Level.Type.destroyBlock)
                l.progression++;
        }

        DestroyBlock();
    }

    hpText.text = Statistics._instance.GetSuffix(hp);

    if (coloring) {
        sr.color = Color.Lerp(startColor, fadeColor, 1 - (float)(hp / maxHp));
        hpText.color = sr.color;
        sp.color = new Color(sr.color.r, sr.color.g, sr.color.b, 80f / 255f);
    }

    StopAllCoroutines();
    StartCoroutine(Scale(scaleDif));
}

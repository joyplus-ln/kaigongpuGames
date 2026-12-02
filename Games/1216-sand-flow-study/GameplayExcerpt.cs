// Sand Flow Workshop · 流沙拼图 · SandSimulator.ExtractExposedPixels
// 扫描限制在底部四行与桶中心左右各八列，达到本次容量上限就停止。
public int ExtractExposedPixels(int centerGridX, byte colorId, int maxCount, List<Vector2Int> extractedPositions = null)
{
    int extracted = 0;

    int minY = GRID_SIZE - 4; // only extract from bottom 4 rows
    for (int y = GRID_SIZE - 1; y >= minY && extracted < maxCount; y--)
    {
        for (int dx = -8; dx <= 8 && extracted < maxCount; dx++)
        {
            int x = centerGridX + dx;
            if (x < 0 || x >= GRID_SIZE) continue;

            int idx = y * GRID_SIZE + x;
            if (grid[idx] != colorId) continue;

            grid[idx] = 0;

            if (extractedPositions != null)
                extractedPositions.Add(new Vector2Int(x, y));

            FlyingParticle fp;
            fp.x = x;
            fp.y = y;
            fp.tx = centerGridX;
            fp.ty = 85;
            fp.vx = (centerGridX - x) * 0.05f + (Random.value - 0.5f) * 2f;
            fp.vy = -Random.value * 2f - 1f;
            fp.colorId = colorId;
            particles.Add(fp);

            extracted++;
        }
    }

    return extracted;
}

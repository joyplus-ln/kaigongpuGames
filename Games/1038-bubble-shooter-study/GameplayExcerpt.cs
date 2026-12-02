using System;
using System.Collections.Generic;

namespace KaigongpuGames.Examples
{
    public static class BubbleBankShot
    {
        // 给瞄准线计算折点。所用墙坐标应已扣除泡泡半径，上方为 Y 增大的方向。
        public static List<(double X, double Y)> TraceAim(
            double originX, double originY, double directionX, double directionY,
            double leftWall, double rightWall, double roofY, int maxBounces)
        {
            if (!(leftWall < rightWall && originX >= leftWall && originX <= rightWall && originY <= roofY))
                throw new ArgumentException("The starting point must lie inside the playfield.");
            if (!(directionY > 0) || double.IsNaN(directionX) || double.IsInfinity(directionX) || double.IsInfinity(directionY))
                throw new ArgumentException("The shot must have a finite direction pointing upward.");
            if (maxBounces < 0)
                throw new ArgumentOutOfRangeException(nameof(maxBounces));

            var points = new List<(double X, double Y)> { (originX, originY) };
            double x = originX;
            double y = originY;
            double dx = directionX;
            int bounces = 0;

            while (true)
            {
                double wallX = dx < 0 ? leftWall : rightWall;
                double wallTime = dx == 0 ? double.PositiveInfinity : (wallX - x) / dx;
                double roofTime = (roofY - y) / directionY;

                // 每段只走到最先命中的边界，侧墙只反转水平速度。
                if (roofTime <= wallTime)
                {
                    if (roofTime > 0)
                        points.Add((x + dx * roofTime, roofY));
                    return points;
                }

                y += directionY * wallTime;
                x = wallX;
                if (wallTime > 0)
                    points.Add((x, y));
                if (bounces == maxBounces)
                    return points;

                dx = -dx;
                bounces++;
            }
        }
    }
}

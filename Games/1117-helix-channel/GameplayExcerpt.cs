// Helix Channel（旋槽迷宫） · DragRotate.RotateByInput
// 只允许解锁拖动的环响应，旋转角度按输入量乘转速，输入停止时同步停掉转动声。
public void RotateByInput(float horizontalAxis)
{
    if (canDrag)
    {
        xAxisRotation = horizontalAxis;
        transform.rotation *= Quaternion.AngleAxis(xAxisRotation * speed, Vector3.down);

        if (xAxisRotation != 0)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
            audioSource.Stop();
    }
}

// Beaconwake Workshop · 语素追踪者 · PlayerController.OnTriggerEnter
// 再次拾到同类道具会停止旧计时协程，随后启动新的倒计时。
private void OnTriggerEnter(Collider other)
{
    if (GameManager.Instance.GameState == GameState.Playing)
    {
        if (other.CompareTag("Obstacle")) //Hit obstacle -> die
        {
            Die(0.2f);
            cameraController.ShakeCamera();
            GameManager.Instance.PlayerExplodes(transform.position, 0f);
            uIManager.HideLaserModeTime();
            uIManager.HideMagnetModeTime();
        }
        else //Hit items
        {
            ItemController itemControl = other.GetComponent<ItemController>();
            if (itemControl.itemType == ItemType.LASER) //Laser item
            {
                inLaserMode = true;
                SetLaserState(true);
                if (laserModeCoroutine != null)
                    StopCoroutine(laserModeCoroutine);
                laserModeCoroutine = StartCoroutine(CountDownLaserModeTime());
            }
            else if (itemControl.itemType == ItemType.MAGNET) //Magnet item
            {
                inMagnetMode = true;
                if (magnetModeCoroutine != null)
                    StopCoroutine(magnetModeCoroutine);
                magnetModeCoroutine = StartCoroutine(CountDownMagnetModeTime());
            }
        }
    }
}

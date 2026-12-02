// Droppy Tower · 摆臂叠高楼 · CubeController.OnJointBreak
// 首次处理断裂才扣除分数和方块数，同时下移吊钩等下一次投放的基准位置。
private void OnJointBreak(float breakForce)
{
    gameObject.transform.localPosition = oriPos;
    cubeRigid.linearVelocity = Vector3.zero;
    if (!perfect)
        PlayerController.LastPosXCube = PlayerController.LastPosXCube - biasDistance;
    if (leftRightDistance < 0)
    {
        reverseForce = -20;
    }
    else
    {
        reverseForce = 20;
    }
    cubeRigid.isKinematic = false;
    if (!breakFail)
    {
        cubeRigid.mass = 10;
        cubeRigid.constraints = RigidbodyConstraints.None;
        cubeRigid.AddForce(Vector3.down * 4000);
        cubeRigid.useGravity = true;
        cubeRigid.angularDamping = 6;
        cubeRigid.linearVelocity = new Vector3(reverseForce, 0, -20);
        if (gameObject.transform.childCount > 0)
        {
            for (int i = 0; i < gameObject.transform.childCount; i++)
            {
                particle = gameObject.transform.GetChild(i);
                particle.parent = null;
            }
        }
        fail = true;
        if (oldCube != null && oldCube.GetComponent<CubeController>().cubeNumber != 1 && PlayerController.breakCount < 3)
        {
            oldCube.GetComponent<Rigidbody>().isKinematic = false;
            PlayerController.breakCount += 1;
        }
        breakFail = true;
        ScoreManager.Instance.AddScore(-1);
        GameManager.Instance.playerController.SetCubeNumber(-1);
        PlayerController.originHookPosition -= new Vector3(0, PlayerController.height, 0);
        PlayerController.originRopePosition -= new Vector3(0, PlayerController.height, 0);
        PlayerController.oriCubeOnTopPosition -= new Vector3(0, PlayerController.height, 0);
        PlayerController.countCoroutine += 1;
    }
}

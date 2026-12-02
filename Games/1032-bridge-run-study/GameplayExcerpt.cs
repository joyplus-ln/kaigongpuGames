// Bridge Run · CharacterManager.OnTriggerEnter
// 可收集砖进入角色容器，踏上对手台阶时必须消耗一块存砖才能换成己方颜色。
private void OnTriggerEnter(Collider other)
{
    if (other.gameObject.CompareTag("Collectable"))
    {
        print("Yooo Collectable");
        other.gameObject.GetComponent<StairController>().popUP();
        boxContainerController.addNewStair(other.gameObject.transform);
    }

    if (other.gameObject.CompareTag("EnnemieBuildStairs"))
    {
        print("Yoooo Walking On Ennemie Build Stairs");
        canBuildStairs = getCurrentCollectedStairs() > 0;
        if (canBuildStairs)
        {
            boxContainerController.removeStair();
            other.gameObject.transform.parent.GetComponent<StairBuilderController>().addNewStairByPos(other.gameObject.transform.localPosition,this.color);
            Destroy(other.gameObject);

        }
        else
        {
            StairsManager.instance.makecollectables(currentEtape, false, this.color);

            other.gameObject.transform.parent.GetComponent<StairBuilderController>().stopPlayerMoving(this.transform.position);
        }
    }
}

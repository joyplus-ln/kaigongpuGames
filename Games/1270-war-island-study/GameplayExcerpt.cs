// War Island · 战争之岛 · flagctr.OnTriggerEnter
// 旗点要求尚未触发且旗帜父物体只剩一个子节点，随后先锁定本次触发。
private void OnTriggerEnter(Collider other)
{
    print("eeeen");
    if(other.gameObject.tag=="Player" && transform.parent.childCount == 1 && !flago)
    {
        flago = true;
        if(gamemanager.instance.getLevel()==0)
        {
            StartCoroutine(falgwin());
        }
        else
        {
            if (gamemanager.instance.getLevel()==UiManager.instance.flagcount)
            {
                StartCoroutine(falgwin());

            }
            else if (gamemanager.instance.getLevel() > UiManager.instance.flagcount)
            {
                if(UiManager.instance.flagcount>=7)
                {
                    StartCoroutine(falgwin());
                }
                else if(UiManager.instance.flagcount<7)
                {


                    StartCoroutine(flagupdown());
                }
            }
        }

    }


}

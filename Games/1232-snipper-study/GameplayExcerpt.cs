// Super Snipper · SniperHolder.FixedUpdate
// 物理帧开始先消费一次松手信号，避免把同一次输入重复结算。
void FixedUpdate()
{
    bool released = releasePending;
    releasePending = false;
    RaycastHit hit;
    Vector3 forward = raystartpoint.transform.TransformDirection(Vector3.forward) * 1000;
    if (Physics.Raycast(raystartpoint.transform.position,forward,out hit, 1000) )
    {
        if((released && ScopeOverlay.activeInHierarchy) && !ui.islevelup)
        {

            if (hit.collider.tag == "Head")
            {
                GameObject bullteclone = Instantiate(Bullet);
                bullteclone.transform.position = raystartpoint.transform.position;
                bullteclone.transform.GetChild(0).GetComponent<Camera>().backgroundColor = maincamera.backgroundColor;
                bullteclone.transform.rotation = Quaternion.Euler(bullteclone.transform.eulerAngles.x + maincamera.transform.eulerAngles.x, maincamera.transform.eulerAngles.y, 0);
                Time.timeScale = 0.7f;
                Time.fixedDeltaTime = 0.02F * Time.timeScale;
                OnUnScoped();
                //DOTween.PauseAll();
                if(characters)
                  characters.stopenemeyFollow();
                shootingsound();

            }
            if (hit.collider.tag == "Body")
            {
                GameObject bullteclone = Instantiate(Bullet);
                Destroy(bullteclone.transform.GetChild(0).gameObject);
                bullteclone.transform.position = raystartpoint.transform.position;
                // DOTween.PauseAll();
                if (characters)
                    characters.stopenemeyFollow();
                shootingsound();
            }
            if (hit.collider.tag == "EndWall")
            {

                GameObject bullteclone = Instantiate(Bullet);
                Destroy(bullteclone.transform.GetChild(0).gameObject);
                bullteclone.transform.position = raystartpoint.transform.position;
                OnUnScoped();
                shootingsound();
            }
            if (hit.collider.tag == "Obstacle")
            {
                GameObject bullteclone = Instantiate(Bullet);
                Destroy(bullteclone.transform.GetChild(0).gameObject);
                bullteclone.transform.position = raystartpoint.transform.position;
                //   DOTween.PauseAll();
                if (characters)
                    characters.stopenemeyFollow();
                shootingsound();
            }

        }

    }
    Debug.DrawRay(raystartpoint.transform.position, forward, Color.green);
    scope(released);   
}

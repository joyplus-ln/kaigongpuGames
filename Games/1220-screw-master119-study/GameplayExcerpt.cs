// Screw Master · 打螺丝 119 关 · GameManager.Update
// 普通落点必须不与板件重叠且未锁住，奖励孔则进入专门的解锁流程。
void Update()
{
    if (SettingsPanel.activeSelf)
    {
        Time.timeScale = 0;
    }
    else
    {
        Time.timeScale = 1;
    }

    if (!isGameFinished)
    {
        CheckIfLevelCompleted();
        Timer();
    }



    if (!isGameFinished && !SettingsPanel.activeSelf && Input.GetMouseButtonDown(0))
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D[] hits = Physics2D.GetRayIntersectionAll(ray);

        if (hits.Length > 0)
        {
            BoardHole hole = null;
            Bolt bolt = null;

            for (var i = 0; i < hits.Length; i++)
            {
                if (hits[i].transform.gameObject.layer == 6)
                {
                    bolt = hits[i].transform.GetComponent<Bolt>();
                }
                else if (hits[i].transform.gameObject.layer == 8)
                {
                    hole = hits[i].transform.GetComponent<BoardHole>();
                }
            }

            if (bolt != null && !bolt.Locked)
            {
                if (SelectedBolt == null)
                {
                    PlayClip(selectingBoltSound);
                    bolt.Select();
                    SelectedBolt = bolt;
                }
                else if (SelectedBolt != null)
                {
                    if (SelectedBolt == bolt)
                    {
                        SelectedBolt.Deselect();
                    }
                    else
                    {
                        SelectedBolt.Deselect();
                        bolt.Select();
                        SelectedBolt = bolt;
                    }
                }
            }
            else if (hole != null)
            {
                if (!hole.checkIfCollidingWithBars() && !hole.Locked && !hole.Reward)
                {
                    if (SelectedBolt != null)
                    {
                        PlayClip(PlacingBoltSound);
                        SelectedBolt.transform.position = hole.transform.position;
                        SelectedBolt.Deselect();
                        SelectedBolt = null;
                    }
                }
                else if (hole.Reward)
                {
                    hole.RewardHole();
                }
            }
        }
    }
}

// Hollowdrift Workshop · 黑洞吞噬 · KillCounter.OnTriggerEnter
// 两种单位标签决定从本体还是父物体取属性，名称匹配后收录类型并移除场上的对象。
private void OnTriggerEnter(Collider other)
{
     if (other.gameObject.tag == "NPC")
     {
          eatenEXP = other.transform.parent.gameObject.GetComponent<Stats>().exp;
          UIManger.instance.eatenProcessBar += other.transform.transform.parent.gameObject.GetComponent<Stats>().dmg;
          foreach (GameObject npc in PrefabsCollector.instance.NPC)
          {
               if (other.transform.parent.gameObject.name == npc.transform.name)
               {
                    GameManager.instance._eatenNPC.Add(npc);
                    SoundManager.instance.PlaySound(4);
                    Destroy(other.transform.parent.gameObject);
               }
          }

          Caculating();
     }
     if (other.gameObject.tag == "Player")
     {
          eatenEXP = other.gameObject.GetComponent<Stats>().exp;
          UIManger.instance.eatenProcessBar += other.transform.gameObject.GetComponent<Stats>().dmg;
          foreach (GameObject npc in PrefabsCollector.instance.NPC)
          {
               if (other.gameObject.name == npc.transform.name)
               {
                    GameManager.instance._eatenNPC.Add(npc);
                    SoundManager.instance.PlaySound(4);
                    Destroy(other.transform.gameObject);
               }
          }
          Caculating();
     }
}

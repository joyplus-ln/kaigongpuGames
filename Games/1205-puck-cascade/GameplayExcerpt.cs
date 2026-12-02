// Puck Cascade · 星轨弹盘 · Player.OnCollisionEnter
// 只有命中同类标记且两个盘面的数值相等才增加命中计数并发起后续合成。
private void OnCollisionEnter(Collision other) {
    if(other.gameObject.tag == "Player")
    {

        if(gameObject.GetComponent<Player>().value == other.gameObject.GetComponent<Player>().value)
        {  
            GameObject.FindGameObjectWithTag("Game Manager").GetComponent<GameManager>().count += 1;
            GameObject.FindGameObjectWithTag("Game Manager").GetComponent<GameManager>().CheckCollision(other.gameObject.transform, gameObject.GetComponent<Player>().value, other.gameObject);
        }

    }
}

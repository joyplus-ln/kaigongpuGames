// Emberfall Swarm · 余火虫潮 · EnemyManager.OnTriggerEnter2D
// 四类武器命中各自触发死亡处理并增加击杀数，碰到玩家仅关闭跟随。
private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Bolt"))
    {
        Audio.Play();
        Bolt.SetActive(true);
        Bolt.GetComponent<TextMeshProUGUI>().color = Color.red;
        Bolt.GetComponent<TextMeshProUGUI>().text = "" + ValueAdd;
        this.gameObject.GetComponent<Animator>().Play("ZombieDeath");
        (Instantiate(HitEffect, transform.position, transform.rotation) as GameObject).transform.SetParent(BloodLocalisation.transform);
        Manager.GetComponent<GameManager>().CurrentKilled += 1;
        StartCoroutine(AnimationController());
    }
    if (other.CompareTag("ball"))
    {
        Audio.Play();
        Bolt.SetActive(true);
        Bolt.GetComponent<TextMeshProUGUI>().text = "" + ValueAdd;
        this.gameObject.GetComponent<Animator>().Play("ZombieDeath");
        (Instantiate(HitEffect, transform.position, transform.rotation) as GameObject).transform.SetParent(BloodLocalisation.transform);
        Manager.GetComponent<GameManager>().CurrentKilled += 1;
        StartCoroutine(BallController());
    }        
    if (other.CompareTag("Fire"))
    {
        Audio.Play();
        Bolt.SetActive(true);
        Bolt.GetComponent<TextMeshProUGUI>().text = "" + ValueAdd;
        this.gameObject.GetComponent<Animator>().Play("ZombieDeath");
        (Instantiate(HitEffect, transform.position, transform.rotation) as GameObject).transform.SetParent(BloodLocalisation.transform);
        Manager.GetComponent<GameManager>().CurrentKilled += 1;
        StartCoroutine(BallController());
    }
    if (other.CompareTag("Spiner"))
    {
        Audio.Play();
        Bolt.SetActive(true);
        Bolt.GetComponent<TextMeshProUGUI>().text = "" + ValueAdd;
        this.gameObject.GetComponent<Animator>().Play("ZombieDeath");
        (Instantiate(HitEffect, transform.position, transform.rotation) as GameObject).transform.SetParent(BloodLocalisation.transform);
        Manager.GetComponent<GameManager>().CurrentKilled += 1;
        StartCoroutine(AnimationController());
    }
    if (other.CompareTag("Player"))
    {
        Audio.Play();
        FollowPlayer = false;
    }
}

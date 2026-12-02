// Dusk Bulwark · Enermy.OnTriggerEnter2D
// 三类攻击物都扣血并检查死亡，其中普通子弹在命中后还会被销毁。
private void OnTriggerEnter2D(Collider2D collision)
{
    if (isDad)
    {
        return;
    }
    if (collision.gameObject.CompareTag("Finish"))
    {
        Audio.Play();
        ChangeAnimation(attack_name);
    }
    if (collision.gameObject.CompareTag("Bullet"))
    {
        HP -= collision.gameObject.GetComponent<Bullet>().shanghai;
        var a = Instantiate(UItexte, UItransfrom).GetComponent<Text>();
        a.text = collision.gameObject.GetComponent<Bullet>().shanghai.ToString();
        Destroy(a.gameObject, 1f);
        if (HP <= 0)
        {
            ChangeAnimation(dead_name);
        }
        Destroy(collision.gameObject);
        Audio.Play();
    }
    if (collision.gameObject.CompareTag("Bolt"))
    {
        HP -= collision.gameObject.GetComponent<Bullet>().shanghai;
        var a = Instantiate(UItexte, UItransfrom).GetComponent<Text>();
        a.text = collision.gameObject.GetComponent<Bullet>().shanghai.ToString();
        Destroy(a.gameObject, 1f);
        if (HP <= 0)
        {
            ChangeAnimation(dead_name);
        }
        Audio.Play();
    }
    if (collision.gameObject.CompareTag("Spiner"))
    {
        HP -= collision.gameObject.GetComponent<Bullet>().shanghai;
        var a = Instantiate(UItexte, UItransfrom).GetComponent<Text>();
        a.text = collision.gameObject.GetComponent<Bullet>().shanghai.ToString();
        Destroy(a.gameObject, 1f);
        if (HP <= 0)
        {
            ChangeAnimation(dead_name);
        }
        Audio.Play();
    }
}

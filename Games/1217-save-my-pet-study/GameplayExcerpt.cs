// Save My Pet · 画线保护小狗 · BeeController.OnCollisionEnter2D
// 蜜蜂碰到狗会触发受伤，撞进水或熔岩则销毁自身。
private void OnCollisionEnter2D(Collision2D collision)
{
    if(collision.gameObject.tag == "Line")
    {
        StartToAttack();
    }

    if (collision.gameObject.tag == "Bee")
    {
        StartToAttack();
    }

    if (collision.gameObject.tag == "Dog")
    {
        StartToAttack();
        collision.gameObject.GetComponent<DogController>().Hurt();
    }

    if (collision.gameObject.tag == "Lava" || collision.gameObject.tag == "Water")
    {
        Instantiate(deathVfx, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}

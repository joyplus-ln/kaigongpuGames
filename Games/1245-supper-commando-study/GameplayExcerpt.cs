// Frontier Relay Workshop · 英雄突击队 · Player.Jump
// 地面起跳补满空中跳跃计数，离地再次触发时先扣减次数。
public void Jump()
{
    if (!isPlaying)
        return;

    if (forceStannding)
        return;

     if (controller.collisions.below)
    {
        if(input.y == -1)
        {
            controller.JumpDown();
            return;
        }

        velocity.y = maxJumpVelocity;

        if (JumpEffect)
            SpawnSystemHelper.GetNextObject(JumpEffect, true).transform.position = transform.position;

        SoundManager.PlaySfx(jumpSound, jumpSoundVolume);
        numberOfJumpLeft = numberOfJumpMax;
    }
    else
    {
        numberOfJumpLeft--;
        if (numberOfJumpLeft > 0)
        {
            anim.SetTrigger("doubleJump");
            velocity.y = minJumpVelocity;

            if (JumpEffect)
                SpawnSystemHelper.GetNextObject(JumpEffect, true).transform.position = transform.position;
            SoundManager.PlaySfx(jumpSound, jumpSoundVolume);
        }
    }
}

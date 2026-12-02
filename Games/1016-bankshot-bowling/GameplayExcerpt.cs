// Bankshot Bowling（弹墙保龄球） · RayCastReflection.Reflections
// 每次命中都扣减传播距离并按表面法线反射，只有标记为 Mirror 的碰撞体才继续追踪下一段。
void Reflections()
{
    //clamp the number of reflections between 1 and int capacity  
    nReflections = Mathf.Clamp(nReflections, 1, nReflections);
    ray = new Ray(goTransform.position, goTransform.forward);
    //start with just the origin
   // lineRenderer.positionCount = 1;
   // lineRenderer.SetPosition(0, goTransform.position);
    float remainingLength = maxLength;
    pos.Clear();
    playerPos.Clear();
    playerPos.Add(transform.position);

    //bounce up to n times
    for (int i = 0; i < nReflections; i++)
    {
        // ray cast
        if (Physics.Raycast(ray.origin, ray.direction, out hit, remainingLength, layerMask))
        {
            //we hit, update line renderer
           // lineRenderer.positionCount += 1;
           // lineRenderer.SetPosition(lineRenderer.positionCount - 1, hit.point);
            // update remaining length and set up ray for next loop
            remainingLength -= Vector3.Distance(ray.origin, hit.point);
            if (!pos.Contains(hit.point)) {
                pos.Add(hit.point);
                playerPos.Add(hit.point);
            }
            ray = new Ray(hit.point, Vector3.Reflect(ray.direction, hit.normal));

            pathLine.active = true;
            pathLine.Draw();

            // break loop if we don't hit a Mirror
            if (hit.collider.tag != "Mirror")
                break;


        }

        else
        {
            // We didn't hit anything, draw line to end of ramainingLength
            //lineRenderer.positionCount += 1;
            //lineRenderer.SetPosition(lineRenderer.positionCount - 1, ray.origin + ray.direction * remainingLength);
            break;
        }
    }
}

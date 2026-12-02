// Lantern Chase · 捉迷藏 · FieldOfView.FindVisibleTargets
// 通过角度限制和障碍射线检测后才加入可见列表，再把最近的目标设为当前目标。
		private void FindVisibleTargets()
		{
			Targets.Clear();
            Collider[] targetsInViewRadius = Physics.OverlapSphere(transform.position, _radius, TargetMask);

            for (int i = 0; i < targetsInViewRadius.Length; i++)
			{
				Transform target = targetsInViewRadius[i].transform;
				Vector3 dirToTarget = (target.position - transform.position).normalized;
				if (Vector3.Angle(transform.forward, dirToTarget) < _angle / 2)
				{
					float dstToTarget = Vector3.Distance(transform.position, target.position);
					if (!Physics.Raycast(transform.position, dirToTarget, dstToTarget, ObstacleMask))
					{
						Targets.Add(target);
					}
				}
			}

			Target = null;
            var minDistance = float.MaxValue;
            foreach (var target in Targets)
            {
                var distance = Vector3.Distance(target.position, transform.position);
                if (distance <= minDistance)
                {
                    minDistance = distance;
					Target = target;
                }
            }
		}

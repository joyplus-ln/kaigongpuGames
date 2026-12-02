// Colonyroute Workshop · 蚂蚁军团 · FreeDraw.TravelTo
// 相邻两点决定围栏长度、朝向与中点，普通画线模式则在更新样条后刷新导航网格。
    void TravelTo(Vector3 des)
	{
        line.positionCount++;
        line.SetPosition(line.positionCount - 1, des);
        if(createObstacle && line.positionCount > 1)
		{
			segmentObstacleDirection = line.GetPosition(line.positionCount - 1) - line.GetPosition(line.positionCount - 2);
			cloneObstacle = Instantiate(obstacleOriginal, transform);
			cloneObstacle.transform.localScale = new Vector3(
				cloneObstacle.transform.localScale.x,
				cloneObstacle.transform.localScale.y,
				segmentObstacleDirection.magnitude);
			cloneObstacle.transform.forward = segmentObstacleDirection;
			cloneObstacle.transform.position = Vector3.Lerp(line.GetPosition(line.positionCount - 1), line.GetPosition(line.positionCount - 2), 0.5f);
            cloneObstacle.gameObject.SetActive(true);

            obstacles.Add(cloneObstacle);
		}

        lastPoint = des;
        if (line.positionCount > spline.nodes.Count)
            spline.AddNode(new SplineNode(Vector3.zero, Vector3.zero));
        spline.nodes[spline.nodes.Count - 1].Position = des;
        spline.nodes[spline.nodes.Count - 1].Up = Vector3.up;
        splineMesh.CreateMeshes();
        if(!createObstacle)
		{
            Gameplay.Instance.UpdateNavMesh();
        }
    }

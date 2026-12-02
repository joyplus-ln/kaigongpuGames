// Reedcoil Workshop · 贪吃蛇 · Snake.AddBodypartMain
// 新增节跟随上一个尾节，第一节则跟随蛇头。
public void AddBodypartMain()
{
    //Handle exceptions
    if (!bodyPartsHolder)
        return;

    Vector3 addPos;
    if (lastBodypart)
    {
        addPos = lastBodypart.transform.position;
    }
    else
    {
        addPos = transform.position;
    }

    GameObject nbp = Instantiate(bodyPart, addPos, Quaternion.Euler(90, 0, 0)) as GameObject;
    bodyParts.Add(nbp);
    nbp.GetComponent<BodypartController>().partIndex = totalBodyParts;
    nbp.GetComponent<BodypartController>().owner = this.gameObject;

    if (lastBodypart)
        nbp.GetComponent<BodypartController>().target = lastBodypart.transform;
    else
        nbp.GetComponent<BodypartController>().target = headPart.transform;

    //Skin settings - bodyparts
    nbp.GetComponent<BodypartController>().bodyShape.sprite = SkinManager.instance.GetBodySkin(skinID);

    nbp.name = "Body-" + totalBodyParts;
    nbp.transform.parent = bodyPartsHolder.transform;
    nbp.transform.localPosition = new Vector3(
        nbp.transform.localPosition.x /*+ (i * 0.25f * -1)*/,
        nbp.transform.localPosition.y,
        /*nbp.transform.localPosition.z +*/ ((totalBodyParts + 1) * 0.0001f));

    totalBodyParts++;

    //Set last bodypart
    lastBodypart = nbp;

    UpdateSize(totalBodyParts);
}

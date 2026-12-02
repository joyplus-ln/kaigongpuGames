// Family Farm · 家园农场镇 · Odat.OnMouseUpAsButton
// 普通流程把地块分为空地、生长中和已成熟三种，教程进度则单独接管播种或收割提示。
private void OnMouseUpAsButton()
{
    if (!EventSystem.current.IsPointerOverGameObject(0))
    {
        if (PlayerPrefs.GetInt("dangdichuyen") == 0)
        {
            if (!PlayerPrefs.HasKey("huongdan"))
            {
                DialogDiChuyen.instance.Close();
                MainCamera.instance.dongdialognho();
                if (spr.sprite == null)
                {
                    dialogHG.instance.open();
                }
                else
                {
                    if (time > 0)
                    {
                        //cay dang lon
                        PlayerPrefs.SetString("chonodat", gameObject.name);
                        if (Application.systemLanguage == SystemLanguage.Vietnamese)
                            DialogTime.instance.hienTime(transform.position, BatDauGame.instance.ns.data[idcay].ten, time, timegoc);
                        else
                            DialogTime.instance.hienTime(transform.position, BatDauGame.instance.ns.data[idcay].name, time, timegoc);
                        DialogTime.instance.sokc = time / 60 + 1;
                    }
                    else
                    {
                        //cay da lon
                        Liem.instance.open(transform.position);
                        DialogShop.instance.close();
                        Kho.instance.Close();
                    }
                }
            }
            else//ton tai huong dan
            {
                if (PlayerPrefs.GetInt("huongdan") < 7)
                {
                    Liem.instance.open(transform.position);
                    HuongDan.instance.taykeoui2.SetActive(true);
                    HuongDan.instance.bantaychi.SetActive(false);
                    HuongDan.instance.ThongBao("Kéo liềm để thu hoạch!", "Pull the sickle to harvest!");

                }
                if (PlayerPrefs.GetInt("huongdan") == 7 || PlayerPrefs.GetInt("huongdan") == 8)
                {
                    PlayerPrefs.SetInt("huongdan", 8);
                    DialogDiChuyen.instance.Close();
                    MainCamera.instance.dongdialognho();
                    dialogHG.instance.open();
                    HuongDan.instance.bantaychi.SetActive(false);
                    HuongDan.instance.taykeoUi.SetActive(true);
                }
                if(PlayerPrefs.GetInt("huongdan") == 8)
                {
                    HuongDan.instance.ThongBaoCamera("Kéo hạt giống để trồng", "Pull seeds to plant");
                }
            }
        }
    }
}

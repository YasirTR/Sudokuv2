using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MenuScripts : MonoBehaviour
{
    public Save save;
    public TextMeshProUGUI text,textX,textY;
    private void Start()
    {
        text.text = save.howmuchX + "x" + save.howmuchX;
        textX.text = save.howmuchX + "x";
        textY.text = save.howmuchY + "x";
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
    public void plus()
    {
        if (save.howmuchX<=9)
        {
            save.howmuchY = save.howmuchX;
            save.howmuchX++;
            save.howmuchY++;
            text.text = save.howmuchX + "x" + save.howmuchX;
        }
    }

    public void plusx()
    {
        if (save.howmuchX <= 9)
        {
            save.howmuchX++;
            textX.text = save.howmuchX + "x";
        }
    }
    public void plusy()
    {
        if (save.howmuchY <= 9)
        {
            save.howmuchY++;
            textY.text = save.howmuchY + "x";
        }
    }
    public void minus()
    {
        if (save.howmuchX >= 4)
        {
            save.howmuchY = save.howmuchX;
            save.howmuchX--;
            save.howmuchY--;
            text.text = save.howmuchX + "x" + save.howmuchX;

        }

    }
    public void minusx()
    {
        if (save.howmuchX >= 4)
        {
            save.howmuchX--;
            textX.text = save.howmuchX + "x";

        }

    }
    public void minusy()
    {
        if (save.howmuchX >= 4)
        {
            save.howmuchY--;
            textY.text = save.howmuchY + "x";

        }

    }


    public void play()
    {
        Application.LoadLevel(1);
    }
}

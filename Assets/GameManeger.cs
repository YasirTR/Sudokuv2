using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManeger : MonoBehaviour
{
    public int sizeX, sizeY, heart, clickedobjenumber;
    public GameObject obje, posobj, numbercellobj, deadpanel, finishpanel, pausepanel;
    public List<GameObject> objes, selectedcell, xstun, ystun;
    public float posX, posY;
    public Transform transformobj;
    public bool iserase, isloaded, isagain;
    public TextMeshProUGUI heartt;
    public Save save;
    // Start is called before the first frame update
    void Start()
    {
        heartt.text = heart.ToString();

    }
    private void Awake()
    {
        sizeX = save.howmuchX;
        sizeY = save.howmuchY;
        create();
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {


            pausepanel.SetActive(true);
            Time.timeScale = 0;
        }

    }
    public void continuee()
    {
        pausepanel.SetActive(false);
        Time.timeScale = 1;
    }


    public void changetool()
    {
        iserase=!iserase;
    }

    public void loadagin()
    {
        if (!isagain)
        {
            create();
        }
        else
        {
            playthisscene();
        }
    }
    public void newlevel()
    {
        for (int i = 0; i < xstun.Count; i++)
        {
            xstun[i].GetComponent<NumberCellScript>().number = 0;
            StartCoroutine(xstun[i].GetComponent<NumberCellScript>().start2());

        }
        for (int i = 0; i < ystun.Count; i++)
        {
            ystun[i].GetComponent<NumberCellScript>().number = 0;
            StartCoroutine(ystun[i].GetComponent<NumberCellScript>().start2());

        }

        if (!isloaded)
        {
            save.objenumber = new List<int>();
            save.selectedobje = new List<int>();

        }
        for (int i = 0; i < objes.Count; i++)
        {
            Time.timeScale = 1;
            deadpanel.SetActive(false);
            finishpanel.SetActive(false);
            objes[i].GetComponent<Image>().color = Color.white;
            objes[i].GetComponent<CellScript>().start2();
            objes[i].GetComponent<Button>().enabled = true;
            heart = 3;
            heartt.text = heart.ToString();
           
        }
      
    }

    public void create()
    {
        for (int i = 0; i < xstun.Count; i++)
        {
            xstun[i].GetComponent<NumberCellScript>().number = 0;
            StartCoroutine(xstun[i].GetComponent<NumberCellScript>().start2());

        }
        for (int i = 0; i < ystun.Count; i++)
        {
            ystun[i].GetComponent<NumberCellScript>().number = 0;
            StartCoroutine(ystun[i].GetComponent<NumberCellScript>().start2());

        }
        if (!isloaded)
        {
            save.objenumber = new List<int>();
            save.selectedobje = new List<int>();
        }
        posX = (-50 * sizeX);
        for (int i = 0; i < sizeX; i++)
        {
            GameObject obj = Instantiate(numbercellobj);
            posX += 100;
            obj.transform.SetParent(posobj.transform);
            obj.transform.localPosition = new Vector3(posX, posY, 0);
            if (i == 0)
            {
                transformobj = obj.transform;
            }
            obj.name = i + "0";
            xstun.Add(obj);
        }
        posY -= 100;
        posX = (-50 * sizeX);
        for (int i = 0; i < sizeY; i++)
        {
            GameObject obj = Instantiate(numbercellobj);
            ystun.Add(obj);
            obj.transform.SetParent(posobj.transform);
            obj.transform.localPosition = new Vector3(posX, posY , 0);
            posY -= 100;
           
            obj.name = i + "1";

        }
        posX = (posobj.transform.position.x)-1130;
        posY =(posobj.transform.position.y)-100;
        int count = 0;
        for (int i = 0; i < sizeY; i++)
        {
            for (int a = 0; a < sizeX; a++)
            {
                GameObject obj = Instantiate(obje);
                objes.Add(obj);
                obj.transform.SetParent(posobj.transform);

                obj.transform.localPosition = new Vector3(posX +transformobj.position.x, posY - transformobj.position.y, 0);
                posX += 100;
                obj.GetComponent<CellScript>().xnumber = a;
                obj.GetComponent<CellScript>().ynumber = i;
                obj.GetComponent<CellScript>().count = count;
                count++;


            }
            posY -= 100;
            posX = (posobj.transform.position.x) - 1130;

        }

       
    }
    public void playthisscene()
    {
        for (int i = 0; i < xstun.Count; i++)
        {
            StartCoroutine(xstun[i].GetComponent<NumberCellScript>().start2());
            xstun[i].GetComponent<NumberCellScript>().number = 0;


        }
        for (int i = 0; i < ystun.Count; i++)
        {
            StartCoroutine(ystun[i].GetComponent<NumberCellScript>().start2());
            ystun[i].GetComponent<NumberCellScript>().number = 0;


        }

        for (int i = 0; i < objes.Count; i++)
        {
            objes[i].GetComponent<Image>().color = Color.white;
            objes[i].GetComponent<Button>().enabled = true;
            clickedobjenumber = 0;
            heart = 3;
            heartt.text = heart.ToString();
            Time.timeScale = 1;
            deadpanel.SetActive(false);
            finishpanel.SetActive(false);
            objes[i].GetComponent<CellScript>().load();
          
        }
        

    }

    public void goback()
    {
        Time.timeScale = 1;
        Application.LoadLevel(0);
    }
}

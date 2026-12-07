using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public class CellScript : MonoBehaviour
{
    public TextMeshProUGUI numbert;
    public int number,totalcell,xnumber,ynumber,count;
    public GameManeger gm;
    public bool selected;   
    void Start()
    {
        start2();
    }

    public void start2()
    {
        // GetComponent<Image>().color = Color.blue;
        gm = GameObject.Find("GameManeger").GetComponent<GameManeger>();
        totalcell = gm.sizeX * gm.sizeY;

        if (!gm.isloaded)
        {

          
            number = Random.Range(1, 10);


            if (Random.Range(0, totalcell) >= (totalcell / 3) * 2)
            {

                gm.selectedcell.Add(gameObject);
                selected = true;
                gm.xstun[xnumber].GetComponent<NumberCellScript>().number += number;
                gm.ystun[ynumber].GetComponent<NumberCellScript>().number += number;
            }
            save();
        }
        else
        {
            load();
        }
        numbert.text = number.ToString();
    }
    private void Awake()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void clicked()
    {
        gameObject.GetComponent<Button>().enabled = false;
        gm.clickedobjenumber++;
        if (!gm.iserase)
        {
            if (selected)
            {
                GetComponent<Image>().color = Color.red;
                gm.xstun[xnumber].GetComponent<NumberCellScript>().setnumber2(number);
                gm.ystun[ynumber].GetComponent<NumberCellScript>().setnumber2(number);
            }
            else
            {
                GetComponent<Image>().color = Color.blue;
                gm.heart--;

            }
        }
        else
        {
            if (selected)
            {
                gm.heart--;
                GetComponent<Image>().color = Color.red;
                gm.xstun[xnumber].GetComponent<NumberCellScript>().setnumber2(number);
                gm.ystun[ynumber].GetComponent<NumberCellScript>().setnumber2(number);
            }
            else
            {
                GetComponent<Image>().color = Color.blue;

            }
            Debug.Log("mavi");

           
        }
        if (gm.heart<=0)
        {
            gm.deadpanel.SetActive(true);
            Time.timeScale = 0;
            
        }
        gm.heartt.text = gm.heart.ToString();

        int totalcell = gm.sizeX * gm.sizeY;
        if (gm.clickedobjenumber==totalcell)
        {
            gm.finishpanel.SetActive(true);            
            Time.timeScale = 0;
        }

    }
    public void save()
    {
       
        gm.save.objenumber.Add(number);
        if (selected)
        {
            gm.save.selectedobje.Add(1);
            
        }
        else
        {
            gm.save.selectedobje.Add(0);
        }
    }
    public void load()
    {       
        number = gm.save.objenumber[count];
        
        if (gm.save.selectedobje[count]== 1)
        {
            selected = true;
            gm.xstun[xnumber].GetComponent<NumberCellScript>().number += number;
            gm.ystun[ynumber].GetComponent<NumberCellScript>().number += number;

        }

    }
}

using System.Collections;
using UnityEngine;
using TMPro;

public class NumberCellScript : MonoBehaviour
{
    public TextMeshProUGUI numbert,number2t;
    public int number,number2;
    public GameManeger gm;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(start2());
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setnumber2(int n)
    {
        number2 += n;
        number2t.text = number2.ToString();

    }
    public IEnumerator start2()
    {

        yield return new WaitForSeconds(0.01f);
        numbert.text = number.ToString();
        number2t.text = "";
        number2 = 0;
        if (number<=0)
        {
            Debug.Log("00");

            var namelengt = gameObject.name.ToCharArray();
            gm = GameObject.Find("GameManeger").GetComponent<GameManeger>();
            int number2 = (int)char.GetNumericValue(namelengt[0]);
            int number3 = (int)char.GetNumericValue(namelengt[1]);
            int a = 0;
            if (number3==0)
            {
                Debug.Log("111");
                int r = Random.Range(0, gm.xstun.Count);
                gm.selectedcell.Add(gm.objes[r]);
                gm.objes[r].GetComponent<CellScript>().selected = true;
                number += gm.objes[r].GetComponent<CellScript>().number;
                gm.ystun[gm.objes[r].GetComponent<CellScript>().ynumber].GetComponent<NumberCellScript>().number += gm.objes[r].GetComponent<CellScript>().number;
                if (!gm.isloaded)
                {
                    gm.objes[r].GetComponent<CellScript>().save();
                }

            }
            else if(number3==1)
            {
                Debug.Log("221");
                int r = Random.Range(0, gm.ystun.Count);
                gm.selectedcell.Add(gm.objes[r]);
                gm.objes[r].GetComponent<CellScript>().selected = true;
                number += gm.objes[r].GetComponent<CellScript>().number;
                gm.xstun[gm.objes[r].GetComponent<CellScript>().xnumber].GetComponent<NumberCellScript>().number += gm.objes[r].GetComponent<CellScript>().number;
                if (!gm.isloaded)
                {
                    gm.objes[r].GetComponent<CellScript>().save();
                }

            }
            else
            {
                
                Debug.Log("boþ");
                Debug.Log(number3);
            }
            
        }
        StopCoroutine(start2());
        

    }

    private void OnEnable()
    {
        StartCoroutine(start2());

    }
}

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GoodOrBad : MonoBehaviour
{
    List<string> foods = new List<string> { "Apple(Clone)", "Banana(Clone)", "Onigiri(Clone)", "Cake(Clone)" };
    List<string> bads = new List<string> { "Onigiri(Clone)", "Hamburger(Clone)", "Cheese(Clone)", "Cake(Clone)" };
    // Start is called before the first frame update
    void Start()
    {
        int seekScore = 0;
        int guardScore = 0;
        bool investigation = false;
        if (investigation == true)
        {
            CheckSeek(guardScore,seekScore);
        } 
        else if (investigation == false)
        {
            NotCheckSeek(seekScore);
        }

    }

    public int NotCheckSeek(int seekScore)
    {
        for (int i = 0; i < foods.Count; i++)
        {
            if (foods[i] == "Apple(Clone)")
            {
                seekScore += 2;
            }
            else if (foods[i] == "Watermelon(Clone)")
            {
                seekScore += 3;
            }
            else if (foods[i] == "Cherry(Clone)")
            {
                seekScore += 4;
            }
            else if (foods[i] == "Banana(Clone)")
            {
                seekScore += 5;
            }
            if (foods[i] == "Onigiri(Clone)")
            {
                seekScore += 7;
            }
            else if (foods[i] == "Hamburger(Clone)")
            {
                seekScore += 8;
            }
            else if (foods[i] == "Cheese(Clone)")
            {
                seekScore += 9;
            }
            else if (foods[i] == "Cake(Clone)")
            {
                seekScore += 10;
            }
        }
        return seekScore;
    }

    public (int, int) BadSeek(int seekScore, int guardScore)
    {
        for (int i = 0; i < foods.Count; i++)
        {
         
            if (foods[i] == "Apple(Clone)")
            {
                seekScore += 2;
            }
            else if (foods[i] == "Watermelon(Clone)")
            {
                seekScore += 3;
            }
            else if (foods[i] == "Cherry(Clone)")
            {
                seekScore += 4;
            }
            else if (foods[i] == "Banana(Clone)")
            {
                seekScore += 5;
            }
            
            else if (foods[i] == "Onigiri(Clone)")
            {
                seekScore -= 7;
                guardScore += 7;
            }
            else if (foods[i] == "Hamburger(Clone)")
            {
                seekScore -= 8;
                guardScore += 8;
            }
            else if (foods[i] == "Cheese(Clone)")
            {
                seekScore -= 9;
                guardScore += 9;
            }
            else if (foods[i] == "Cake(Clone)")
            {
                seekScore -= 10;
                guardScore += 10;
            }
            
        }
        return (seekScore, guardScore);
    }

    public (int,int) CheckSeek(int seekScore, int guardScore)
    {
        int keepScore = 0;
        if (foods.Any(x => bads.Any(y => y == x)))
        {
            Debug.Log("Human food found!");
            BadSeek(seekScore, guardScore);
        }
        else
        {
            Debug.Log("No human food found!");
            for (int i = 0; i < foods.Count; i++)
            {
                if (foods[i] == "Apple(Clone)")
                {
                    keepScore += 2;
                }
                else if (foods[i] == "Watermelon(Clone)")
                {
                    keepScore += 3;
                }
                else if (foods[i] == "Cherry(Clone)")
                {
                    keepScore += 4;
                }
                else if (foods[i] == "Banana(Clone)")
                {
                    keepScore += 5;
                }
            guardScore -= keepScore / 2;
            seekScore += keepScore + (keepScore / 2);
            }
        }
        return (seekScore, guardScore);
    }

    // Update is called once per frame
    void Update()
    {

    }
}

    

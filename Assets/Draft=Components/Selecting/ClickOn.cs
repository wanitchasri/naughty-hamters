using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickOn : MonoBehaviour 
{

    [SerializeField]
    private Material red;
    [SerializeField]
    private Material green;
    
    List<string> checkFoods = new List<string>{"Apple(Clone)", "Banana(Clone)", "Watermelon(Clone)", "Cherry(Clone)"
                                            , "Cheese(Clone)", "Hamburger(Clone)", "Onigiri(Clone)", "Cake(Clone)"};
    List<string> foods = new List<string>();

    List<string> checkHamsters = new List<string>{"Red(Clone)", "Green(Clone)", "Blue(Clone)", "Yellow(Clone)"};
    List<string> hamsters = new List<string>();

    private MeshRenderer myRend;

    [HideInInspector]
    public bool currentlySelected = false;

    // Start is called before the first frame update
    void Start()
    {
        myRend = GetComponent<MeshRenderer>();
        ClickMe();
    }

    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log(hit.transform.name);
                if (checkFoods.Contains(hit.transform.name))
                {
                    foods.Add(hit.transform.name);
                    Debug.Log(string.Join(", ", foods));
                    Destroy(hit.transform.gameObject);
                } else if (checkHamsters.Contains(hit.transform.name))
                {
                    hamsters.Add(hit.transform.name);
                    Debug.Log(string.Join(", ", hamsters));
                    Destroy(hit.transform.gameObject);
                } else 
                {

                }

            }
            
        }
    }
    public void ClickMe()
    {
        if (currentlySelected == false)
        {
            // myRend.material = red;
        }
        else
        {
            // myRend.material = green;
            // KeepItem();
        }
    }
    public void CheckCal()
    {
        for (int i = 0; i < foods.Count; i++)
        {
            if (foods[i] == "Apple(Clone)")
            {
                // score += 2;
            }
            else if (foods[i] == "Watermelon(Clone)")
            {
                // score += 3;
            }
            else if (foods[i] == "Cherry(Clone)")
            {
                // score += 4;
            }
            else if (foods[i] == "Banana(Clone)")
            {
                // score += 5;
            }
            else if (foods[i] == "Onigiri(Clone)")
            {
                // score += 7;
            }
            else if (foods[i] == "Hamburger(Clone)")
            {
                // score += 8;
            }
            else if (foods[i] == "Cheese(Clone)")
            {
                // score += 9;
            }
            else if (foods[i] == "Cake(Clone)")
            {
                // score += 10;
            }
        }
    }
}

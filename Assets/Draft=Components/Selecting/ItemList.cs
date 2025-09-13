using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ItemList : MonoBehaviour
{
    public GameObject[] objects;
    List<string> foods = new List<string> { "Apple(Clone)", "Banana(Clone)", "Watermelon(Clone)", "Cherry(Clone)" };
    public void Start()
    {
        for (int i = 0; i < foods.Count; i++)
        {
            string collected_food = foods[i];
            string RC = RemoveClone(collected_food);
            for (int x = 0; x < objects.Length; x++)
            {
                if (RC == objects[x].name)
                {
                    if (foods.IndexOf(foods[i]) == 0)
                    {
                        Debug.Log(objects[x].name);
                        transform.position = new Vector3(22.8f, 15.21f, -4.78f);
                        Instantiate(objects[x], transform.position, Quaternion.identity);
                        break;
                    }
                    else if (foods.IndexOf(foods[i]) == 1)
                    {
                        Debug.Log(objects[x].name);
                        transform.position = new Vector3(23.72f, 15.19f, -4.78f);
                        Instantiate(objects[x], transform.position, Quaternion.identity);
                        break;
                    }
                    else if (foods.IndexOf(foods[i]) == 2)
                    {
                        Debug.Log(objects[x].name);
                        transform.position = new Vector3(24.819f, 15.15f, -4.78f);
                        Instantiate(objects[x], transform.position, Quaternion.identity);
                        break;
                    }
                    else if (foods.IndexOf(foods[i]) == 3)
                    {
                        Debug.Log(objects[x].name);
                        transform.position = new Vector3(25.97f, 15.11f, -4.65f);
                        Instantiate(objects[x], transform.position, Quaternion.identity);
                        break;
                    }
                    else if (foods.IndexOf(foods[i]) == 4)
                    {
                        Debug.Log(objects[x].name);
                        transform.position = new Vector3(27.02f, 15.16f, -4.65f);
                        Instantiate(objects[x], transform.position, Quaternion.identity);
                        break;
                    }
                    else if (foods.IndexOf(foods[i]) == 5)
                    {
                        Debug.Log(objects[x].name);
                        transform.position = new Vector3(28.22f, 15.21f, -4.65f);
                        Instantiate(objects[x], transform.position, Quaternion.identity);
                        break;
                    }

                }
            }

        }

    }
    public string RemoveClone(string collected_food)
    {
        if (collected_food == "Apple(Clone)")
        {
            collected_food = "Apple";

        }
        else if (collected_food == "Banana(Clone)")
        {
            collected_food = "Banana";
        }
        else if (collected_food == "Watermelon(Clone)")
        {
            collected_food = "Watermelon";
        }
        else if (collected_food == "Cherry(Clone)")
        {
            collected_food = "Cherry";
        }
        else if (collected_food == "Cheese(Clone)")
        {
            collected_food = "Cheese";
        }
        else if (collected_food == "Hamburger(Clone)")
        {
            collected_food = "Hamburger";
        }
        else if (collected_food == "Onigiri(Clone)")
        {
            collected_food = "Onigiri";
        }
        else if (collected_food == "Cake(Clone)")
        {
            collected_food = "Cake";
        }
        return collected_food;
    }

}


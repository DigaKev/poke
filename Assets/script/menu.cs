using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class menu : MonoBehaviour
{
    private Canvas Canvas;
    public Image Menu;
    public GameObject Cursor;
    public float min = -406;
    public float max = 406;
    public int NbMenu = 7;
    public int SelectMenu = 1;
    public float xPos = -228;
    private bool action = false;

    // Start is called before the first frame update
    void Start()
    {
        Canvas = gameObject.GetComponent<Canvas>();
        Canvas.enabled = false;

        Cursor.transform.localPosition = new Vector3(xPos, max);
        Cursor.GetComponent<SpriteRenderer>().enabled = false;
    }





    // Update is called once per frame
    void FixedUpdate()
    {
        if (UnityEngine.Input.GetAxis("Select") == 1 && Canvas.enabled == false && !action)
        {
            action = true;
            Canvas.enabled = true;
            Cursor.GetComponent<SpriteRenderer>().enabled = true;

        }
        else if (UnityEngine.Input.GetAxis("Select") == 1 && Canvas.enabled == true && !action)
        {
            action = true;
            Canvas.enabled = false;
            Cursor.GetComponent<SpriteRenderer>().enabled = false;
        }

        if (UnityEngine.Input.GetAxis("Vertical") > 0 && Canvas.enabled == true && !action && (Cursor.transform.localPosition.y + 812 / 6) <= max)
        {
            action = true;
            Cursor.transform.localPosition = new Vector3(xPos, Cursor.transform.localPosition.y + 135f, 0);
            SelectMenu = SelectMenu - 1;
        }

        if (UnityEngine.Input.GetAxis("Vertical") < 0 && Canvas.enabled == true && !action && (Cursor.transform.localPosition.y - 812 / 6) >= min)
        {
            action = true;
            Cursor.transform.localPosition = new Vector3(xPos, Cursor.transform.localPosition.y - 135f, 0);
            SelectMenu = SelectMenu + 1;
        }

        if (UnityEngine.Input.GetAxis("Select") == 0 && UnityEngine.Input.GetAxis("Vertical") == 0)
        {
            action = false;
        }


        if (UnityEngine.Input.GetAxis("A") >= 0.1f && SelectMenu == 1)
        {
            Cursor.GetComponent<SpriteRenderer>().enabled = false;
            Menu.enabled = false;

        }
    }
}

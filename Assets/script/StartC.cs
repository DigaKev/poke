using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StartC : MonoBehaviour
{
    public GameObject Etoile;

    public float xMax = 1019;
    public float xMin = -1100;
    private float xx;
    public bool anim = false;
    // Start is called before the first frame update
    void Start()
    {
        Etoile.GetComponent<RectTransform>().localPosition = new Vector3(xMax,0,0);
        xx = xMax;
        StartCoroutine(wait(14f));
    }


    IEnumerator wait(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
        anim = true;
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (Etoile.GetComponent<RectTransform>().localPosition.x > xMin && anim)
        {
            xx = xx - 16;
            Etoile.GetComponent<RectTransform>().localPosition = new Vector3(xx, 0, 0);
        }
        
    }
}

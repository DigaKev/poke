using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class destroy : MonoBehaviour
{
    void Start()
    {
        gameObject.SetActive(true);
        Animator anim = GetComponent<Animator>();
        float duree = anim.GetCurrentAnimatorStateInfo(0).length;
        Debug.Log(duree);
        Destroy(gameObject, duree);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class maleAnim : MonoBehaviour
{
    public Animator playerAnimator;
    public SpriteRenderer renderer;
    //public Animator buissonAnim;
    public float startValue = 0f;
    public float valuex = 0f;   // valeur de départ
    public float valuey = 0f;   // valeur de départ
    public float duration = 0.5f; // durée en secondes pour ajouter +15
    public bool mov = false;
    public bool inBush = false;

    public Canvas canvas;

    private int lastDep = 0;
    public int currentDep = -1;

    public GameObject prefab; // Le GameObject à copier
    private GameObject copie;

    private bool canRight, canLeft, canUp, canDown;

    // Start is called before the first frame update
    void Start()
    {
        playerAnimator.Play("male_idle", 0, 0f);

    }

    IEnumerator AddValueOverTimex(float amount, float duration)
    {
        mov = true;
        float start = valuex;
        float end = start + amount;
        float elapsed = 0f;
        renderer.enabled = false;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            valuex = Mathf.Lerp(start, end, elapsed / duration); // interpolation linéaire
            gameObject.transform.localPosition = new Vector3(valuex, gameObject.transform.localPosition.y, 0);
            yield return null; // attend la frame suivante
        }

        valuex = end; // s'assure que la valeur finale est bien atteinte
        gameObject.transform.localPosition = new Vector3(startValue + amount, gameObject.transform.localPosition.y, 0);
        Debug.Log(startValue < (startValue + amount));
        if (inBush == true && startValue < (startValue + amount))
        {
            copie = Instantiate(prefab, new Vector3(startValue + amount , gameObject.transform.localPosition.y - 3, 0), Quaternion.identity);
            copie.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
        }
        if (inBush == true && startValue > (startValue + amount))
        {
            copie = Instantiate(prefab, new Vector3(startValue + amount , gameObject.transform.localPosition.y - 3, 0), Quaternion.identity);
            copie.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
        }
        mov = false;
    }

    IEnumerator AddValueOverTimey(float amount, float duration)
    {
        mov = true;
        float start = valuey;
        float end = start + amount;
        float elapsed = 0f;
        renderer.enabled = false;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            valuey = Mathf.Lerp(start, end, elapsed / duration); // interpolation linéaire
            gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, valuey, 0);
            yield return null; // attend la frame suivante
        }

        valuey = end; // s'assure que la valeur finale est bien atteinte
        gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, startValue+amount, 0);
        Debug.Log(startValue < (startValue + amount));
        if (inBush == true && startValue < (startValue + amount))
        {
            copie = Instantiate(prefab, new Vector3(gameObject.transform.localPosition.x, startValue + amount - 3, 0), Quaternion.identity);
            copie.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
        }
        if (inBush == true && startValue > (startValue + amount))
        {
            copie = Instantiate(prefab, new Vector3(gameObject.transform.localPosition.x, startValue + amount - 3, 0), Quaternion.identity);
            copie.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
        }
        mov = false;
    }


    IEnumerator wait(float duration)
    {
        mov = true;
        var savecurr = currentDep;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            //Debug.Log(savecurr);
            yield return null; // attend la frame suivante
        }
        lastDep = savecurr;
        mov = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "herbes")
        {
            inBush = true;
        }
        
    }
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "herbes")
        {
            inBush = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == "herbes")
        {
            inBush = false;
        }
    }


    private void Update()
    {
        if (canvas.isActiveAndEnabled == false)
        {
            canRight = true;
            canLeft = true;
            canUp = true;
            canDown = true;
            // Origine du rayon = position de l’objet
            Vector2 origine = transform.position;

            // Direction du rayon (ici vers la droite)
            Vector2 direction = Vector2.right;
            // Longueur du rayon
            float distance = 20f;
            int layerMask = ~LayerMask.GetMask("Player"); // inverse = ignore ce layer
            RaycastHit2D[] hit = Physics2D.RaycastAll(origine, direction, distance);

            foreach (RaycastHit2D colliders in hit)
            {
                if (colliders.collider.gameObject.CompareTag("collider")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canRight = false;
                }
                if (colliders.collider.gameObject.CompareTag("colliderDown")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canRight = false;
                }
            }

            direction = Vector2.left;
            hit = Physics2D.RaycastAll(origine, direction, distance);

            foreach (RaycastHit2D colliders in hit)
            {
                if (colliders.collider.gameObject.CompareTag("collider")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canLeft = false;
                }
                if (colliders.collider.gameObject.CompareTag("colliderDown")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canLeft = false;
                }
            }
            direction = Vector2.up;
            hit = Physics2D.RaycastAll(origine, direction, distance);

            foreach (RaycastHit2D colliders in hit)
            {
                if (colliders.collider.gameObject.CompareTag("collider")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canUp = false;
                }
                if (colliders.collider.gameObject.CompareTag("colliderDown")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canUp = false;
                }
            }
            direction = Vector2.down;
            hit = Physics2D.RaycastAll(origine, direction, distance);

            foreach (RaycastHit2D colliders in hit)
            {
                if (colliders.collider.gameObject.CompareTag("collider")) // on ignore les Player
                {
                    Debug.Log("Objet trouvé : " + colliders.collider.gameObject.name + " | Tag : " + colliders.collider.gameObject.tag);
                    canDown = false;
                }

            }


            if (mov == true)
            {
                //buissonAnim.SetBool("mov", true);

            }
            else
            {
                if (inBush == true)
                {
                    renderer.enabled = true;
                }

                //buissonAnim.SetBool("mov", false);
            }

            if (Input.GetAxis("run") == 0 && Input.GetAxis("Horizontal") > 0 && mov == false)
            {
                if (lastDep != 2)
                {
                    currentDep = 2;
                    playerAnimator.Play("male_idle_r");
                    StartCoroutine(wait(0.2f));
                }
                else
                {
                    if (canRight)
                    {
                        mov = true;
                        startValue = gameObject.transform.localPosition.x;
                        valuex = gameObject.transform.localPosition.x;
                        StartCoroutine(AddValueOverTimex(16f, duration));
                        playerAnimator.SetInteger("Deplacement", 2);
                    }
                }
            }

            if (Input.GetAxis("run") == 0 && Input.GetAxis("Horizontal") < 0 && mov == false)
            {
                if (lastDep != -2)
                {
                    currentDep = -2;
                    playerAnimator.Play("male_idle_l");
                    StartCoroutine(wait(0.2f));
                }
                else
                {
                    if (canLeft)
                    {
                        mov = true;
                        startValue = gameObject.transform.localPosition.x;
                        valuex = gameObject.transform.localPosition.x;
                        StartCoroutine(AddValueOverTimex(-16f, duration));
                        playerAnimator.SetInteger("Deplacement", -2);
                    }
                }
            }

            if (Input.GetAxis("run") == 0 && Input.GetAxis("Vertical") > 0 && mov == false)
            {
                if (lastDep != 1)
                {
                    currentDep = 1;
                    playerAnimator.Play("male_idle_u");
                    StartCoroutine(wait(0.2f));
                }
                else
                {
                    if (canUp)
                    {
                        mov = true;
                        startValue = gameObject.transform.localPosition.y;
                        valuey = gameObject.transform.localPosition.y;
                        StartCoroutine(AddValueOverTimey(16f, duration));
                        playerAnimator.SetInteger("Deplacement", 1);
                    }
                }

            }

            if (Input.GetAxis("run") == 0 && Input.GetAxis("Vertical") < 0 && mov == false)
            {
                if (lastDep != -1)
                {
                    currentDep = -1;
                    playerAnimator.Play("male_idle");
                    StartCoroutine(wait(0.2f));
                }
                else
                {
                    if (canDown)
                    {
                        mov = true;
                        startValue = gameObject.transform.localPosition.y;
                        valuey = gameObject.transform.localPosition.y;
                        StartCoroutine(AddValueOverTimey(-16f, duration));
                        playerAnimator.SetInteger("Deplacement", -1);
                    }
                }
            }

            if (Input.GetAxis("Vertical") == 0 && Input.GetAxis("Horizontal") == 0)
            {
                playerAnimator.SetInteger("Deplacement", 0);
            }


        }




    }
}

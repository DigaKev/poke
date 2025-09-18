using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class text : MonoBehaviour
{
    public TextMeshProUGUI sourceTMP;   // Texte source (ex: "Chat")
    public Transform parentUI;          // Panel avec HorizontalLayoutGroup
    public GameObject lettrePrefab;     // Prefab = Image UI vide
    public float tr = 14;
    public float lastx = 0f;
    public float scale = 0.05f;
    public string coloro = "white";

    private Dictionary<char, Sprite> dictionnaireSprites;

    void Start()
    {
        //tr = //scale / 0.02f * 14f;
        Sprite[] sprites = Resources.LoadAll<Sprite>("LettersWhite");
        // Charger tous les sprites dans Resources/Letters/
        if (coloro == "white")
        {
            sprites = Resources.LoadAll<Sprite>("LettersWhite");
        }
        if (coloro == "black")
        {
            sprites = Resources.LoadAll<Sprite>("LettersBlack");
        }
        if (coloro == "orange")
        {
            sprites = Resources.LoadAll<Sprite>("LettersOrange");
        }

        dictionnaireSprites = new Dictionary<char, Sprite>();

        foreach (Sprite s in sprites)
        {
            string nom = s.name;

            // Si c’est une majuscule (avec "_")
            if (nom.EndsWith("_") && nom.Length == 2)
            {
                char cle = nom[0]; // "A_" → 'A'
                dictionnaireSprites[cle] = s;
            }
            // Sinon, c’est une minuscule
            else if (nom.Length == 1)
            {
                char cle = nom[0]; // "a" → 'a'
                dictionnaireSprites[cle] = s;
            }else if (nom == "Space")
            {
                dictionnaireSprites[' '] = s; // Associe le sprite "SPACE" au caractère espace
            }
        }

        ConvertirTexte();

        lettrePrefab.SetActive(false);
    }

    public void ConvertirTexte()
    {

        string texte = sourceTMP.text;
        Debug.Log(texte);



        foreach (char c in texte)
        {
            Debug.Log(c);
            if (dictionnaireSprites.ContainsKey(c))
            {
                
                GameObject lettreObj = Instantiate(lettrePrefab, parentUI);
                lettreObj.GetComponent<SpriteRenderer>().sprite = dictionnaireSprites[c];
                RectTransform rt = lettreObj.GetComponent<RectTransform>();
                if (lastx == 0)
                {
                    rt.anchoredPosition = new Vector2(parentUI.GetComponent<RectTransform>().anchoredPosition.x + tr, 0);
                    lastx = rt.anchoredPosition.x;
                }
                else
                {
                    rt.anchoredPosition = new Vector2(lastx + tr, 0);
                    lastx = rt.anchoredPosition.x;
                }



                // Ancre et pivot = Middle Left
                rt.anchorMin = new Vector2(0f, 0.5f);
                rt.anchorMax = new Vector2(0f, 0.5f);
                rt.pivot = new Vector2(0f, 0.5f);

                // Position locale 0.02f
                rt.localScale = new Vector2(scale, scale); // marge de 10 px depuis la gauche
                Debug.Log("lu");
            }
            else
            {
                Debug.LogWarning("Pas de sprite pour la lettre : " + c);
            }

            sourceTMP.text = "";
        }
    }
}

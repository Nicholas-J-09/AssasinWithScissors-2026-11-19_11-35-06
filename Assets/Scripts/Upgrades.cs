using Unity.ProjectAuditor.Editor.Core;
using UnityEngine;
using UnityEngine.UI;

public class Upgrades : MonoBehaviour
{
    //get cards which are on the table
    public GameObject p_card;
    private bool haveEnemiesSpawned = false;
    private bool showMenu = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        generateCards();

    }

    // Update is called once per frame
    void Update()
    {
        GameObject[] cards;
        cards = GameObject.FindGameObjectsWithTag("Card");
        int cardCount = cards.Length;

        if(cardCount < 2)
        {
            Destroy(gameObject);
        }
    }

    void generateCards()
    {
        GameObject[] cards;
        cards = GameObject.FindGameObjectsWithTag("Card");
        int cardCount = cards.Length;

        for (int i = cardCount; i < cards.Length; i++)
        {
            Destroy(cards[i]);
        }

        if (cardCount < 1)
        {
            GameObject card1 = Instantiate(p_card);
            card1.transform.position = new Vector3(-80.0f, 2.0f, 0);
            card1.transform.SetParent(gameObject.transform, false);

            GameObject card2 = Instantiate(p_card);
            card2.transform.position = new Vector3(80.0f, 2.0f, 0);
            //card2.transform.position = transform.position + new Vector3(40, 10, 10);
            card2.transform.SetParent(gameObject.transform, false);
        }



        
    }
}

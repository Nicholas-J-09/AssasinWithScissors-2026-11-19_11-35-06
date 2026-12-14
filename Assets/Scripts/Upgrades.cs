using Unity.ProjectAuditor.Editor.Core;
using UnityEngine;
using UnityEngine.UI;

public class Upgrades : MonoBehaviour
{
    //---------prefab ---------

    //get cards which are on the table
    public GameObject p_card;

    void Start()
    {
        generateCards();

    }

    void Update()
    {
        //get amount of cards in the scene
        GameObject[] cards;
        cards = GameObject.FindGameObjectsWithTag("Card");
        int cardCount = cards.Length;

        //if the number of cards in the scene is lesser than two (aka. player has chosen one already)
        //then destroy the upgrade menu immediately.
        if(cardCount < 2)
        {
            Destroy(gameObject);
        }
    }

    void generateCards()
    {
        //get all cards in scene
        GameObject[] cards;
        cards = GameObject.FindGameObjectsWithTag("Card");
        int cardCount = cards.Length;

        //ensure all cards which could possibly be left over in the scene are destroyed
        for (int i = cardCount; i < cards.Length; i++)
        {
            Destroy(cards[i]);
        }

        //create 2 cards if there are no cards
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

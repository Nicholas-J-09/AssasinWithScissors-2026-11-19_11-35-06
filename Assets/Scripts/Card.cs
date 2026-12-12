using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{

    enum cardtype
    {
        CHI_BOOST,// lasts for whole game, is stackable
        HEALTH_BOOST, // lasts for whole game, is stackable.
        THOUSAND_DEMON_DAGGERS, //lasts for the usage of the thousand demon dagger
        SPLIT_SCISSORS, //ability which lasts a minute
        SUMMON_MINION, //ability which lasts a minute
        EGG_DISGUISE, //ability which lasts a minute
        INCREASE_SPEED, //lasts sfor whole game. is stackable.
        INCREASE_SCISSOR_DAMAGE //lasts the whole game. is stackable.
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void healPlayer()
    {
        Debug.Log("healed player");


        GameObject myEventSystem = GameObject.Find("EventSystem");
        myEventSystem.GetComponent<UnityEngine.EventSystems.EventSystem>().SetSelectedGameObject(null);
        Destroy(gameObject);
    }
}

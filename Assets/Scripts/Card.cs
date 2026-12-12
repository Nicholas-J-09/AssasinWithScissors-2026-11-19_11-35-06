using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{

    //images
    public Sprite p_ChiBoost;
    public Sprite p_healthBoost;
    public Sprite p_SplitScissors;
    public Sprite p_summonMinion;
    public Sprite p_increaseSpeed;
    public Sprite p_scissorDamage;

    public enum cardtype
    {
        CHI_BOOST = 0,// lasts for whole game, is stackable
        HEALTH_BOOST  = 1, // lasts for whole game, is stackable.
        SPLIT_SCISSORS = 2, //ability which lasts a minute
        SUMMON_MINION = 3, //ability which lasts a minute
        INCREASE_SPEED = 4, //lasts sfor whole game. is stackable.
        INCREASE_SCISSOR_DAMAGE = 5 //lasts the whole game. is stackable.
    }


    public cardtype cardType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //set random type
        cardType = (cardtype)Random.Range(0, 4);

        //set iamge
        switch (cardType)
        {
            case cardtype.CHI_BOOST:
                setImage(p_ChiBoost);
                break;

            case cardtype.HEALTH_BOOST:
                setImage(p_healthBoost);
                break;

            case cardtype.SPLIT_SCISSORS:
                setImage(p_SplitScissors);
                break;

            case cardtype.SUMMON_MINION:
                setImage(p_summonMinion);
                break;

            case cardtype.INCREASE_SPEED:
                setImage(p_increaseSpeed);
                break;

            case cardtype.INCREASE_SCISSOR_DAMAGE:
                setImage(p_SplitScissors);
                break;


        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CardEffect()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        Player player = playerObj.GetComponent<Player>();
        switch (cardType)
        {
            case cardtype.CHI_BOOST: player.setChi(player.getChi() + 10); break;

            case cardtype.HEALTH_BOOST:
                player.setMaxHealth(player.getMaxHealth() + 10);
                player.setHealth(player.getHealth() + 10);
                break;

            case cardtype.SPLIT_SCISSORS: break;

            case cardtype.SUMMON_MINION: break;

            case cardtype.INCREASE_SPEED:
                player.setSpeed(player.getSpeed() + 2);
                break;

            case cardtype.INCREASE_SCISSOR_DAMAGE: break;


        }

        GameObject myEventSystem = GameObject.Find("EventSystem");
        myEventSystem.GetComponent<UnityEngine.EventSystems.EventSystem>().SetSelectedGameObject(null);
        Destroy(gameObject);

    }
    private void setImage(Sprite sprite)
    {
        GetComponent<Image>().sprite = sprite;


    }
}

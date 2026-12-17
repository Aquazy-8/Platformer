using UnityEngine;
using TMPro;
public class Coin : MonoBehaviour
{

    public AudioClip collectClip;
    private TextMeshProUGUI coinText;

    private void Start()
    {
        coinText = GameObject.FindWithTag("coinText").GetComponent<TextMeshProUGUI>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.PlaySFX(collectClip, 0.4f);
            if (gameObject.tag == "Amethyst")
            {
                player.coins += 2;
            }
            if (gameObject.tag == "Emerald")
            {
                player.coins++;
            }

            coinText.text = player.coins.ToString();

            Destroy(gameObject);
            Debug.Log("Total Coins: " + player.coins);
        }
    }
}

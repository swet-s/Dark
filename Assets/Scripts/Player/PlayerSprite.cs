using UnityEngine;

public static class PlayerSprite 
{
    public static void ChangeSprite(GameObject player, int index, Sprite normal, Sprite blue, Sprite bow)
    {
        Sprite chosen = normal;
        if (index == 1)
            chosen = blue;
        else if (index == 2)
            chosen = bow;

        if (chosen != null)
            player.GetComponent<SpriteRenderer>().sprite = chosen;
    }

}

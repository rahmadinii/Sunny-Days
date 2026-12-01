using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public enum CollectibleType { Clover, Sunflower, RottenClover }
    public CollectibleType itemType;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            switch (itemType)
            {
                case CollectibleType.Clover://semanggi fresh
                    GameManager.instance.AddMoney(0);
                    break;
                case CollectibleType.Sunflower://bunga mataharinya
                    GameManager.instance.ChangeEnergy(+5);
                    break;
                case CollectibleType.RottenClover://semanggi busuk
                    GameManager.instance.ChangeEnergy(-2);
                    break;
            }

            Destroy(gameObject);
        }
    }
}

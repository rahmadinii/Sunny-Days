using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int money = 0;
    public int energy = 100;

    public Text moneyText;
    public Text energyText;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateUI();
    }

    public void ChangeEnergy(int amount)
    {
        energy += amount;
        UpdateUI();
    }
    

    void UpdateUI()
    {
        moneyText.text = "Uang: " + money.ToString();
        energyText.text = "Energi: " + energy.ToString();
    }
}

using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;

public class MixingStation : MonoBehaviour
{
    public List<string> requiredIngredients = new List<string> { "Vodka", "Soda" };
    public List<string> placedIngredients = new List<string>();

    public GameObject mixButton;

    public GameObject serveButton;

    public bool gameEnded;

    public Texture vodkaSoda;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ingredient"))
        {
            Debug.Log("Holy shit its my dad");
            Ingredient ingredient = other.GetComponent<Ingredient>();

            if (ingredient != null)
            {
                placedIngredients.Add(other.name);
                ingredient.inCookingStation = true;
                Debug.Log($"Added {other.name} to cooking station.");
                CheckRecipe();
            }
        }
    }

    void CheckRecipe()
    {
        bool hasAllIngredients = true;
        foreach (string ingredient in requiredIngredients)
        {
            if (!placedIngredients.Contains(ingredient))
            {
                hasAllIngredients = false;
                break;
            }
        }

        if (hasAllIngredients)
        {
            Debug.Log("Ingredients in! Drink is ready to mix.");
            mixButton.SetActive(true);
        }
    }

    public void Mix()
    {
        Debug.Log("Drink has been mixed! Ready to serve!");
        serveButton.SetActive(true);
        mixButton.SetActive(false);
        gameObject.GetComponent<RawImage>().texture = vodkaSoda;
    }
    public void Serve()
    {
        Debug.Log("Drink has been served");
        gameEnded = true;
    }
}
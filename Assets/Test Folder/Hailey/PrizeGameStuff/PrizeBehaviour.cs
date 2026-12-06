using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
public class PrizeBehaviour : MonoBehaviour, IPointerClickHandler
{
    private Prize prize;

    public PrizeMiniGameNew gameController;

    public bool correctClicked;

    void Update()
    {
        prize = gameObject.GetComponent<PrizeContainer>().thisPrize;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (prize == gameController.requestedPrize)
        {
            Debug.Log("Requested prize has been selected.");
            correctClicked = true;
        }
        else
        {
            Debug.Log("Incorrect choice. Please try again.");
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ChangeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public Image targetImage;
    public Sprite normalSprite;
    public Sprite hoverSprite;
    // Start is called before the first frame update
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        targetImage.sprite = hoverSprite;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetImage.sprite = normalSprite;
    }
}

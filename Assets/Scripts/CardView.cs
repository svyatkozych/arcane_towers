using UnityEngine;
using UnityEngine.UI;

/// <summary>Візуальний віджет однієї карти (рука гравця в HUD і плитки вибору колоди в меню).</summary>
public class CardView
{
    public RectTransform Root;
    public Image Bg;
    public Image Icon;
    public Text Name;
    public Text Cost;

    /// <summary>active = карту можна використати (HUD) або вона вибрана в колоду (меню); selected = підсвітка золотом.</summary>
    public void Show(CardData card, bool active, bool selected)
    {
        Name.text = card.displayName;
        Cost.text = card.cost.ToString();

        Color tint;
        Sprite s = UiKit.GetIcon(card, out tint);
        Icon.sprite = s;
        Icon.enabled = s != null;
        tint.a = active ? 1f : 0.4f;
        Icon.color = tint;

        Color baseColor = card is SpellData ? UiKit.SpellCard : UiKit.UnitCard;
        Bg.color = selected ? UiKit.Gold : (active ? baseColor : UiKit.DisabledCard);
        Root.localScale = selected ? new Vector3(1.06f, 1.06f, 1f) : Vector3.one;
    }
}

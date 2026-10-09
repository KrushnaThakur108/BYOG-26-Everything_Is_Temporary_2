using UnityEngine;
using UnityEngine.UI;

public class PortraitManager : MonoBehaviour
{
    [Header("Portrait Slots")]
    public Image leftPortrait;
    public Image centerPortrait;
    public Image rightPortrait;

    [Header("Character Sprites")]
    public Sprite thiefSprite;
    public Sprite lawyerSprite;
    public Sprite chiefSprite;
    public Sprite actressSprite;
    public Sprite sumiSprite;
    public Sprite kaguyaSprite;
    public Sprite bankClerkSprite;


    // ---------------------------------------------------------
    // Show a character portrait using speaker + position
    // ---------------------------------------------------------
    public void ShowPortrait(string speaker, PortraitPosition position)
    {
        Sprite sprite = GetCharacterSprite(speaker);

        Image target = GetSlot(position);

        if (target == null)
            return;

        target.sprite = sprite;
        target.enabled = sprite != null;

        // Hide the other portrait slots.
        HideOtherPortraits(position);
    }


    // ---------------------------------------------------------
    // Find the correct sprite from the speaker name
    // ---------------------------------------------------------
    private Sprite GetCharacterSprite(string speaker)
    {
        if (string.IsNullOrEmpty(speaker))
            return null;


        // Thief [Lawyer], Thief [Chief], etc.
        if (speaker.Contains("Thief"))
            return thiefSprite;


        if (speaker.Contains("Thief [Lawyer]"))
            return lawyerSprite;


        if (speaker.Contains("Thief [Chief]"))
            return chiefSprite;


        if (speaker.Contains("Thief [Actress]") ||
            speaker.Contains("Nyameru") ||
            speaker.Contains("Shoujo"))
        {
            return actressSprite;
        }


        if (speaker.Contains("Sumi"))
            return sumiSprite;


        if (speaker.Contains("Kaguya"))
            return kaguyaSprite;


        if (speaker.Contains("Bank Clerk"))
            return bankClerkSprite;


        return null;
    }


    // ---------------------------------------------------------
    // Hide every portrait except the currently speaking one
    // ---------------------------------------------------------
    private void HideOtherPortraits(PortraitPosition position)
    {
        if (position != PortraitPosition.Left)
            HidePortrait(PortraitPosition.Left);

        if (position != PortraitPosition.Center)
            HidePortrait(PortraitPosition.Center);

        if (position != PortraitPosition.Right)
            HidePortrait(PortraitPosition.Right);
    }


    // ---------------------------------------------------------
    // Hide one portrait
    // ---------------------------------------------------------
    public void HidePortrait(PortraitPosition position)
    {
        Image target = GetSlot(position);

        if (target == null)
            return;

        target.sprite = null;
        target.enabled = false;
    }


    // ---------------------------------------------------------
    // Hide all portraits
    // ---------------------------------------------------------
    public void HideAllPortraits()
    {
        HidePortrait(PortraitPosition.Left);
        HidePortrait(PortraitPosition.Center);
        HidePortrait(PortraitPosition.Right);
    }


    // ---------------------------------------------------------
    // Get the correct UI slot
    // ---------------------------------------------------------
    private Image GetSlot(PortraitPosition position)
    {
        switch (position)
        {
            case PortraitPosition.Left:
                return leftPortrait;

            case PortraitPosition.Center:
                return centerPortrait;

            case PortraitPosition.Right:
                return rightPortrait;

            default:
                return null;
        }
    }

}

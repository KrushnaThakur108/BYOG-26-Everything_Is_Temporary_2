using UnityEngine;
using UnityEngine.UI;

public class SimplePortraitManager : MonoBehaviour
{
    [Header("Portrait Slots")]
    [SerializeField] private Image leftPortrait;
    [SerializeField] private Image rightPortrait;

    [Header("Character Sprites")]
    [SerializeField] private Sprite thief;
    [SerializeField] private Sprite lawyer;
    [SerializeField] private Sprite villageChief;
    [SerializeField] private Sprite actress;
    [SerializeField] private Sprite sumi;
    [SerializeField] private Sprite kaguya;
    [SerializeField] private Sprite bankClerk;

    private void Start()
    {
        HideAll();
    }

    public void ShowPortrait(string speaker, PortraitPosition position)
    {
        Sprite sprite = GetSprite(speaker);

        if (sprite == null)
        {
            HideAll();
            return;
        }

        Image target = GetTarget(position);

        if (target == null)
            return;

        target.sprite = sprite;
        target.preserveAspect = true;
        target.gameObject.SetActive(true);

        // Hide the opposite side when only one character is speaking.
        if (position == PortraitPosition.Left)
            rightPortrait.gameObject.SetActive(false);

        if (position == PortraitPosition.Right)
            leftPortrait.gameObject.SetActive(false);
    }

    public void HideAll()
    {
        if (leftPortrait != null)
            leftPortrait.gameObject.SetActive(false);

        if (rightPortrait != null)
            rightPortrait.gameObject.SetActive(false);
    }

    private Image GetTarget(PortraitPosition position)
    {
        switch (position)
        {
            case PortraitPosition.Left:
                return leftPortrait;

            case PortraitPosition.Right:
                return rightPortrait;

            default:
                return null;
        }
    }

    private Sprite GetSprite(string speaker)
    {
        if (string.IsNullOrEmpty(speaker))
            return null;

        // Handles names such as "Thief [Lawyer]"
        if (speaker.Contains("Thief"))
            return thief;

        if (speaker.Contains("Lawyer"))
            return lawyer;

        if (speaker.Contains("Chief"))
            return villageChief;

        if (speaker.Contains("Actress") ||
            speaker.Contains("Nyameru") ||
            speaker.Contains("Shoujo"))
            return actress;

        if (speaker.Contains("Sumi"))
            return sumi;

        if (speaker.Contains("Kaguya"))
            return kaguya;

        if (speaker.Contains("Bank Clerk"))
            return bankClerk;

        return null;
    }
}

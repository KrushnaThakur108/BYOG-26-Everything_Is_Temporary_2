using UnityEngine;
using UnityEngine.UI;

public class PortraitManager : MonoBehaviour
{
    [Header("Portrait Slots")]
    public Image leftPortrait;
    public Image centerPortrait;
    public Image rightPortrait;

    public void ShowPortrait( PortraitPosition position, Sprite sprite)
    {
        Image target = GetSlot(position);

        if (target == null)
            return;

        target.sprite = sprite;
        target.enabled = sprite != null;
    }

    public void HidePortrait(PortraitPosition position)
    {
        Image target = GetSlot(position);

        if (target == null)
            return;

        target.sprite = null;
        target.enabled = false;
    }

    public void HideAllPortraits()
    {
        HidePortrait(PortraitPosition.Left);
        HidePortrait(PortraitPosition.Center);
        HidePortrait(PortraitPosition.Right);
    }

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

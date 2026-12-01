// Sekai.PlayerFrameSelectedPartsVisibleItem
namespace Sekai;

class PlayerFrameSelectedPartsVisibleItem
{
    public PlayerFrameSelectedPartsVisibleItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool isActive)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void Setup(int partsIndex, Action<int> onClick)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B9;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B6:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

}

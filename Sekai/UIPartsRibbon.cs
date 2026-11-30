// Sekai.UIPartsRibbon
namespace Sekai;

class UIPartsRibbon
{
    public UIPartsRibbon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (w8 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void set_Enable(bool value)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void set_MessageKey(string value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B2:
        UnresolvedCall();
    }

    public void set_MessageText(string value)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

}

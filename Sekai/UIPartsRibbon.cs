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
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void set_Enable(bool value)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void set_MessageKey(string value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void set_MessageText(string value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}

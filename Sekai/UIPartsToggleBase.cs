// Sekai.UIPartsToggleBase
namespace Sekai;

class UIPartsToggleBase
{
    protected UIPartsToggleBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        CallIndirect(x9);
        goto B11;

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        CallIndirect(x9);

    B11:
        if (w8 == 0) goto B16;
        TailCall(Sekai.UI.CustomSelectableDefine.PlaySE);

    B13:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B15:
        return;

    B16:
        UnresolvedCall();
        TailCall(Sekai.UI.CustomSelectableDefine.PlaySE);

    B17:
        UnresolvedCall();
    }

    public virtual void Setup(UIPartsToggleBase.State state = (UIPartsToggleBase.State)0)
    {
        TailJumpIndirect(x3);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ToggleDisable()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        if (x9 == 0) goto B7;
        CallIndirect(x10);

    B7:
        TailJumpIndirect(x3);
    }

    public void ToggleOff()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x3);
    }

    public void ToggleOn()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x3);
    }

    public UIPartsToggleBase.State get_ToggleState()
    {
        return Result();
    }

}

// Sekai.SubWindowComponent
namespace Sekai;

class SubWindowComponent
{
    public SubWindowComponent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetBackPanel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B31;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;

    B6:
        ScreenManager.GetUICamera(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B23;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B31;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B31;
        ScreenManager.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.rect;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;
        goto B28;

    B23:
        return;

    B24:
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;
        goto B29;

    B26:
        if (x0 == 0) goto B31;
        _ = UnityEngine.RectTransform.sizeDelta;

    B28:

    B29:
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B31:
        UnresolvedCall();
    }

    private void SetCallback(Action onClose)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x23 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B7;

    B6:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B9;

    B7:
        if (x22 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(Action onClose)
    {
        SubWindowComponent.SetCallback(/* … */);
        TailCall(Sekai.SubWindowComponent.SetBackPanel);
    }

    public Vector2 get_ContentSize()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B2:
        UnresolvedCall();
    }

    public WindowType get_GetWindowType()
    {
        return Result();
    }

    public Vector2 get_WindowSize()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B2:
        UnresolvedCall();
    }

}

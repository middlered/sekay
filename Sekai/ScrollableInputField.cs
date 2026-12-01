// Sekai.ScrollableInputField
namespace Sekai;

class ScrollableInputField
{
    public ScrollableInputField()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityEvent>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 3, 348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public string GetText()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsScrollable()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B4;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s8, s3
        return Result();

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.ScrollableInputField.SwitchScrollType);
    }

    private void SwitchScrollType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B5:
        if (w8 == 0) goto B15;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B23;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B26;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (x0 == 0) goto B26;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B16:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B26;
        // fcmp s8, s3
        UnityEngine.Behaviour.set_enabled(/* … */);
        // fcmp s8, s9
        if (ArmCondition.PL) goto B24;

    B23:
        return;

    B24:
        if (x19 == 0) goto B26;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B26:
        UnresolvedCall();
    }

}

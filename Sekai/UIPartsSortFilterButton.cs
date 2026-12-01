// Sekai.UIPartsSortFilterButton
namespace Sekai;

class UIPartsSortFilterButton
{
    public UIPartsSortFilterButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Setup(Action onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B6:
        UnresolvedCall();
        goto B19;

    B7:
        UnresolvedCall();
        goto B19;

    B8:
        UnresolvedCall();
        goto B19;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        return;

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

    public string get_Text()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public string get_TextKey()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_TextKey(string value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

}

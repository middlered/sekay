// Sekai.CustomProfileEffectCell
namespace Sekai;

class CustomProfileEffectCell
{
    public CustomProfileEffectCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    protected void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void OnClickCell()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;
    }

    public void Setup(CustomProfileEffectCell.ViewData viewData, TweenRotation masterBadgeTween)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public CustomProfileEffectCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<CustomProfileEffectCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<CustomProfileEffectCell> value)
    {
        TailCall(Unresolved);
    }

}

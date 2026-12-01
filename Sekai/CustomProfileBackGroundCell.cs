// Sekai.CustomProfileBackGroundCell
namespace Sekai;

class CustomProfileBackGroundCell
{
    public CustomProfileBackGroundCell()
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

    public void Setup(CustomProfileBackGroundCell.ViewData viewData, TweenRotation masterBadgeTween)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public CustomProfileBackGroundCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<CustomProfileBackGroundCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<CustomProfileBackGroundCell> value)
    {
        TailCall(Unresolved);
    }

}

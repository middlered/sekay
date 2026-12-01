// Sekai.CustomProfileCollectionCell
namespace Sekai;

class CustomProfileCollectionCell
{
    public CustomProfileCollectionCell()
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

    public void Setup(CustomProfileCollectionCell.ViewData viewData, TweenRotation masterBadgeTween)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B4:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetCustomProfileCollectionName(/* … */);
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B12;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public CustomProfileCollectionCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<CustomProfileCollectionCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<CustomProfileCollectionCell> value)
    {
        TailCall(Unresolved);
    }

}

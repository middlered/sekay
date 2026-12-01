// Sekai.StampCell
namespace Sekai;

class StampCell
{
    public StampCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void OnClickCell()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        return;
    }

    public void Setup(StampCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B18;
        _ = MasterStampModel.IsExist;
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterStampModel.AssetBundleName;
        if (w8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B28:
        System.String.Format(/* … */);
        if (x8 != 0) goto B10;
        goto B18;

    B30:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B34:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;

    B10:
        if (x0 == 0) goto B18;
        _ = MasterStampModel.AssetBundleName;
        if (x21 == 0) goto B18;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    public StampCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<StampCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<StampCell> value)
    {
        TailCall(Unresolved);
    }

}

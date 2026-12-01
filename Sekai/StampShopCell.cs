// Sekai.StampShopCell
namespace Sekai;

class StampShopCell
{
    public StampShopCell()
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

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B12;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B18;
        // cmp x10, x9
        if (x0 == 0) goto B12;

    B17:
        TailCall(Sekai.StampShopDetailDialog.Setup);

    B18:
        if (x0 != 0) goto B17;

    B12:
        UnresolvedCall();
    }

    protected void OnClickDetailOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(StampShopCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x21 == 0) goto B17;
        UI.UITextureLoader.Load(/* … */);

    B14:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
    }

    public StampShopCellViewData get_Data()
    {
        return Result();
    }

    public Texture2D get_ImageTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp x10, x9
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public Action<StampShopCell> get_OnPurchase()
    {
        return Result();
    }

    public void set_OnPurchase(Action<StampShopCell> value)
    {
        TailCall(Unresolved);
    }

}

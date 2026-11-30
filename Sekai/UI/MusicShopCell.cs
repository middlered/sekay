// Sekai.UI.MusicShopCell
namespace Sekai.UI;

class MusicShopCell
{
    public MusicShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B6:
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicShopDetailDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickDetailOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(MusicShopCellViewData viewData, TweenRotation masterBadgeTween)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetJacketResourceInfo(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if (x8 == 0) goto B13;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.MusicShopCellView.Setup);

    B13:
        UnresolvedCall();
    }

    public MusicShopCellViewData get_Data()
    {
        return Result();
    }

    public Texture2D get_ImageTexture()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        // cmp x10, x9
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public Action<MusicShopCell> get_OnPurchase()
    {
        return Result();
    }

    public void set_OnPurchase(Action<MusicShopCell> value)
    {
        TailCall(Unresolved);
    }

}

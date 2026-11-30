// Sekai.UI.MusicShopCellDataBase
namespace Sekai.UI;

class MusicShopCellDataBase
{
    protected MusicShopCellDataBase()
    {
        TailCall(System.Object..ctor);
    }

    public virtual void Setup(int shopId, UserShopItem userData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterShopItem(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterShopItem(/* … */);
        UnresolvedCall();
        CallConstructor<MasterShopItemModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterResourceBox(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public MasterMusicDifficultyModel get_MasterMusicDifficulty()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterMusicAllModel.GetMasterMusicDifficulty);

    B2:
        UnresolvedCall();
    }

    public MasterShopItem get_MasterShopItem()
    {
        return Result();
    }

    public MasterMusicAllModel get_MusicAll()
    {
        return Result();
    }

    public MusicDifficulty get_SelectedMusicDifficulty()
    {
        return Result();
    }

    public int get_ShopId()
    {
        return Result();
    }

    public MasterShopItemModel get_ShopItem()
    {
        return Result();
    }

    public UserShopItem get_UserData()
    {
        return Result();
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_MasterShopItem(MasterShopItem value)
    {
        TailCall(Unresolved);
    }

    public void set_MusicAll(MasterMusicAllModel value)
    {
        TailCall(Unresolved);
    }

    public void set_SelectedMusicDifficulty(MusicDifficulty value)
    {
        return;
    }

    public void set_ShopId(int value)
    {
        return;
    }

    private void set_ShopItem(MasterShopItemModel value)
    {
        TailCall(Unresolved);
    }

    public void set_UserData(UserShopItem value)
    {
        TailCall(Unresolved);
    }

}

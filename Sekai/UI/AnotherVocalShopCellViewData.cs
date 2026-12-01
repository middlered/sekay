// Sekai.UI.AnotherVocalShopCellViewData
namespace Sekai.UI;

class AnotherVocalShopCellViewData
{
    public AnotherVocalShopCellViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool ExistsCharacterByUnitType(UnitType unitType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterMusicVocalModel.ExistsCharacterByUnitType);

    B5:
        UnresolvedCall();
    }

    public override void Setup(int shopId, UserShopItem userData)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UI.MusicShopCellDataBase.Setup(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = MasterMusicVocalModel.MusicId;
        if (x20 == 0) goto B14;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        return Result();
    }

    public MasterMusicVocalModel get_MusicVocal()
    {
        return Result();
    }

    public override long get_PublishedAt()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MasterShopItemModel.get_StartAt);

    B5:
        UnresolvedCall();
    }

    private void set_IsLock(bool value)
    {
        return;
    }

    private void set_MusicVocal(MasterMusicVocalModel value)
    {
        TailCall(Unresolved);
    }

}

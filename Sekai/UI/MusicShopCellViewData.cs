// Sekai.UI.MusicShopCellViewData
namespace Sekai.UI;

class MusicShopCellViewData
{
    public MusicShopCellViewData()
    {
        TailCall(System.Object..ctor);
    }

    public override void Setup(int shopId, UserShopItem userData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UI.MusicShopCellDataBase.Setup(/* … */);
        if (x0 == 0) goto B14;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B14;
        _ = MasterMusicModel.MusicCollaborationId;
        if (x20 == 0) goto B14;
        MasterDataManager.GetMasterMusicCollaboration(/* … */);
        TailCall(Unresolved);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public MasterMusicCollaboration get_MusicCollaboration()
    {
        return Result();
    }

    public override long get_PublishedAt()
    {
        if (x0 == 0) goto B3;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MasterMusicModel.get_PublishedAt);

    B3:
        UnresolvedCall();
    }

    private void set_MusicCollaboration(MasterMusicCollaboration value)
    {
        TailCall(Unresolved);
    }

}

// Sekai.Core.VirtualLive.StageModelData
namespace Sekai.Core.VirtualLive;

class StageModelData
{
    public StageModelData(MasterVirtualLiveSetlist setlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B21;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B21;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B21;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B20;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (w8 == 0) goto B18;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B19;

    B18:

    B19:
        CallConstructor<Core.StageInfo>(/* … */);

    B20:
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();
    }

    public Nullable<int> get_MusicId()
    {
        return Result();
    }

    public StageInfo get_StageInfo()
    {
        return Result();
    }

    private void set_MusicId(Nullable<int> value)
    {
        return;
    }

    private void set_StageInfo(StageInfo value)
    {
        TailCall(Unresolved);
    }

}

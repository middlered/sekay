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
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B21;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        VirtualLiveUtility.GetMusicVideoDataId(/* … */);
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B21;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B34;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B36;

    B18:

    B36:
        CallConstructor<Core.StageInfo>(/* … */);

    B34:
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

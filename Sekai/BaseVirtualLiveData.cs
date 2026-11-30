// Sekai.BaseVirtualLiveData
namespace Sekai;

class BaseVirtualLiveData
{
    public BaseVirtualLiveData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public int[] GetCharacterIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B18;
        goto B7;

    B6:
        if (x8 == 0) goto B23;

    B7:
        // cmp x27, x9
        if (ArmCondition.GE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetCharacter3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B23;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B23;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        goto B6;

    B14:
        if (x20 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B17;

    B16:

    B17:
        return Result();

    B18:
        // cmp w9, #1
        if (ArmCondition.LT) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetCharacter3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B23;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x19 == 0) goto B23;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);

    B23:
        UnresolvedCall();
    }

    public virtual List<string> GetDownloadAssetBundleNameList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    protected void LogError(string error)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x10 == 0) goto B4;
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;
    }

    public virtual void Setup()
    {
        return;
    }

    public VirtualLiveAddonSettings get_AddonSettings()
    {
        return Result();
    }

    public int[] get_Character3dIds()
    {
        return Result();
    }

    public IReadOnlyList<MasterMusicVocal> get_MusicVocals()
    {
        return Result();
    }

    public MasterVirtualLiveSetlist get_Setlist()
    {
        return Result();
    }

    public StageModelData get_StageModelData()
    {
        return Result();
    }

    protected void set_AddonSettings(VirtualLiveAddonSettings value)
    {
        TailCall(Unresolved);
    }

    protected void set_Character3dIds(int[] value)
    {
        TailCall(Unresolved);
    }

    protected void set_MusicVocals(IReadOnlyList<MasterMusicVocal> value)
    {
        TailCall(Unresolved);
    }

    protected void set_Setlist(MasterVirtualLiveSetlist value)
    {
        TailCall(Unresolved);
    }

    protected void set_StageModelData(StageModelData value)
    {
        TailCall(Unresolved);
    }

}

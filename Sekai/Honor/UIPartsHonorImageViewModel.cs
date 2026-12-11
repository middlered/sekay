// Sekai.Honor.UIPartsHonorImageViewModel
namespace Sekai.Honor;

class UIPartsHonorImageViewModel
{
    public UIPartsHonorImageViewModel(MasterHonor masterHonor, uint honorLevel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool EnableDedicatedFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B14;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B7:
        if (x8 == 0) goto B14;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B14;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        return Result();

    B10:
        Honor.UIPartsHonorImageViewModel.GetHonorRarity(/* … */);
        // cmp w0, #0
        return Result();

    B19:
        if (x8 == 0) goto B14;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        Honor.UIPartsHonorImageViewModel.GetHonorRarity(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B13;
        return Result();

    B13:
        Honor.UIPartsHonorImageViewModel.GetHonorRarity(/* … */);
        // cmp w0, #3
        return Result();

    B14:
        UnresolvedCall();
    }

    public string GetAssetBundleName()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B4:
        if (x0 == 0) goto B19;
        MasterHonor.IsLiveMasterHonor(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B12;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B20;
        if (x8 == 0) goto B18;

    B12:
        if (x0 == 0) goto B18;
        return Result();

    B14:
        if (x8 == 0) goto B19;
        return Result();

    B16:
        if (x8 == 0) goto B19;
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public HonorRarity GetHonorRarity()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = MasterHonor.Rarity;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B15;
        _ = MasterHonor.Rarity;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B8:
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B14;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B16;
        if (x0 == 0) goto B15;

    B14:
        _ = MasterHonorLevel.HonorRarity;
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public MasterHonorGroup GetMasterHonorGroup()
    {
        return Result();
    }

    public string GetMasterHonorGroupType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool IsMedalDisplayed()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    public void KillIfLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public IEnumerator LoadAssetBundle()
    {
        // Generated implementations: 6, 648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public Nullable<HonorType> TryGetHonorType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B4:
        return Result();
    }

    public void UnloadAssetBundle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (x8 != 0) goto B8;

    B3:
        UnresolvedCall();
        if (x8 == 0) goto B10;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.DisposeWaitOfFrame(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B3;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public AssetBundleLoader get_FrameLoader()
    {
        return Result();
    }

    public string get_MasterHonorAssetBundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_FrameLoader(AssetBundleLoader value)
    {
        TailCall(Unresolved);
    }

}

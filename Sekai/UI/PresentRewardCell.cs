// Sekai.UI.PresentRewardCell
namespace Sekai.UI;

class PresentRewardCell
{
    public PresentRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private UIPartsThumbnail CreateThumbnail(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        _ = UserResource.ResourceType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B12;
        UI.PresentRewardCell.GetMusicVocalJacketFileName(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B12:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.Utility.ResourceBoxUtility.CreateThumbnail);

    B14:
        UnresolvedCall();
    }

    private static string GetMusicVocalJacketFileName(MasterMusicAll musicAll, MasterMusicVocal vocal)
    {
        // Generated implementations: 2, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        if (x20 == 0) goto B26;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x0 != 0) goto B25;

    B14:
        if (x20 == 0) goto B26;
        if (w8 == 0) goto B19;
        if (x1 == 0) goto B20;

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B23;
        goto B26;

    B19:
        UnresolvedCall();
        if (x1 != 0) goto B17;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B26;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x0 == 0) goto B26;

    B25:
        goto B28;

    B26:
        if (x8 == 0) goto B29;

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    private static string GetResourceName(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = UserResource.ResourceType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B11;
        TailCall(System.String.Concat);

    B10:
        TailCall(Sekai.Utility.ResourceBoxUtility.GetResourceName);

    B11:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        return;
    }

    public void Setup(UserPresentData userPresent)
    {
        if (x1 == 0) goto B14;
        TailCall(Sekai.UI.PresentRewardCell.Setup);

    B14:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.PresentRewardCell.CreateThumbnail(/* … */);
        if (x0 == 0) goto B9;
        UIPartsThumbnail.Stretch(/* … */);
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LE) goto B6;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B7;

    B6:

    B7:
        UI.PresentRewardCell.GetResourceName(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public bool get_Enable()
    {
        return Result();
    }

    private void set_Enable(bool value)
    {
        return;
    }

}

// Sekai.UI.PresentRewardCell
namespace Sekai.UI;

class PresentRewardCell
{
    public PresentRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void ApplyNameTextLayout(bool showCaution)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Text.rectTransform;
        if (w20 == 0) goto B7;
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.offsetMax;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp s0, #0.0

    B7:
        if (x21 == 0) goto B12;
        _ = UnityEngine.RectTransform.offsetMin;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        _ = UnityEngine.RectTransform.offsetMax;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B10:
        if (x21 == 0) goto B12;
        TMPro.TMP_Text.set_fontSizeMin(/* … */);
        return;

    B12:
        UnresolvedCall();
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
        TailCall(Sekai.UI.PresentRewardCell.Setup);
    }

    public void Setup(UserResource userResource, string cautionText)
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
        if (x21 == 0) goto B9;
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
        UI.PresentRewardCell.SetupCautionText(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupCautionText(string caution)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B43;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.RectTransform.offsetMin;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;
        if (x0 == 0) goto B43;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.RectTransform.offsetMax;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;
        if (x8 == 0) goto B43;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B35:
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.PresentRewardCell.ApplyNameTextLayout(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B43;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x19 == 0) goto B43;
        CallIndirect(x9);
        return;

    B43:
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

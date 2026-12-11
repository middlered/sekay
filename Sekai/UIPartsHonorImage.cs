// Sekai.UIPartsHonorImage
namespace Sekai;

class UIPartsHonorImage
{
    public UIPartsHonorImage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private string GetCoreImageAssetBundleName(string honorAssetBundleName, string honorType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        _ = HonorCustomize.HasBackground;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterHonorBackground(/* … */);
        if (x0 != 0) goto B13;

    B6:
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        HonorUtility.FindMasterHonorBackgrounds(/* … */);
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B15;
        if (w8 == 0) goto B20;
        if (x0 == 0) goto B15;

    B13:
        if (w9 == 0) goto B18;
        TailCall(Sekai.AssetBundleNames.GetHonorBackgroundAssetBundleName);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.AssetBundleNames.GetHonorBundleName);

    B18:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetHonorBackgroundAssetBundleName);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void KillIfLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.Honor.UIPartsHonorImageViewModel.KillIfLoading);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private IEnumerator LoadAsync(string honorAssetBundleName, string honorRankAssetBundleName, string honorType, HonorSlot slotType, bool emitEffect)
    {
        // Generated implementations: 6, 3876 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadMedalAsync(MasterHonor masterHonor)
    {
        // Generated implementations: 6, 580 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator LoadWordAsync(string honorType, HonorSlot slotType)
    {
        // Generated implementations: 7, 2152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh(MasterHonor master, int level, int clearCount, HonorSlot slotType, UIPartsHonorImage.Size size = (UIPartsHonorImage.Size)2, bool emitEffect = true, HonorCustomize customize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<Honor.UIPartsHonorImageViewModel>(/* … */);
        UnresolvedCall();

    B44:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UIPartsHonorImage.SetSlot(/* … */);
        UIPartsHonorImage.SetScale(/* … */);
        if (x0 == 0) goto B14;
        Honor.UIPartsLiveMasterHonorLevel.Initialize(/* … */);
        if (x22 == 0) goto B45;
        UIPartsHonorImage.KillIfLoading(/* … */);
        if (x0 == 0) goto B15;
        Honor.UIPartsHonorImageViewModel.GetAssetBundleName(/* … */);
        if (x0 == 0) goto B16;
        _ = Honor.UIPartsHonorImageViewModel.MasterHonorAssetBundleName;
        if (x0 == 0) goto B17;
        Honor.UIPartsHonorImageViewModel.GetMasterHonorGroupType(/* … */);
        UIPartsHonorImage.LoadAsync(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B45:
        return;

    B13:
        UnresolvedCall();
        goto B41;

    B14:
        UnresolvedCall();
        goto B41;

    B15:
        UnresolvedCall();
        goto B41;

    B16:
        UnresolvedCall();
        goto B41;

    B17:
        UnresolvedCall();
        goto B41;

    B18:
        UnresolvedCall();
        goto B41;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TailCall(CP.LogUtility.LogException);

    B40:
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsHonorImage.KillIfLoading(/* … */);
        if (x0 == 0) goto B6;
        Honor.UIPartsHonorImageViewModel.UnloadAssetBundle(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void SetHonorFrame(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        Honor.UIPartsHonorImageViewModel.EnableDedicatedFrame(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B28;
        if (x21 == 0) goto B15;
        Honor.UIPartsHonorImageViewModel.GetHonorRarity(/* … */);
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        HonorUtility.GetFrameSpriteName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B28;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B10:
        if (x0 == 0) goto B28;
        Honor.UIPartsHonorImageViewModel.GetHonorRarity(/* … */);
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        HonorUtility.GetFrameSpriteName(/* … */);
        if (x20 == 0) goto B28;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B15:
        if (x8 == 0) goto B28;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B20:
        UnresolvedCall();

    B35:
        if (w8 == 0) goto B37;
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B35;

    B37:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();
    }

    public void SetScale(UIPartsHonorImage.Size size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        HonorUtility.GetScaleFactorValue(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

    public void SetSlot(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.GetSlotSize(/* … */);
        if (x21 == 0) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B28;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B26:
        if (x0 == 0) goto B16;
        UIPartsHonorMedal.SetSlot(/* … */);

    B28:
        if (x0 == 0) goto B16;
        MasterHonor.IsLiveMasterHonor(/* … */);
        if (w0 == 0) goto B15;
        // cmp w20, #1
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localPosition);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupLevelView(MasterHonor masterHonor, string honorType, HonorSlot slotType, AssetBundleLoader assetBundleLoader, bool emitEffect)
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
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B89;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B89;
        if (x20 == 0) goto B36;
        Honor.UIPartsHonorImageViewModel.GetHonorRarity(/* … */);
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        HonorUtility.GetUniqueLevelTextureName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B89;
        if (x22 == 0) goto B89;
        // cmp w8, #1
        if (ArmCondition.LT) goto B84;

    B81:
        if (x0 == 0) goto B89;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B81;
        if (x21 == 0) goto B89;

    B84:
        if (x8 == 0) goto B89;

    B86:
        // cmp x20, x9
        if (ArmCondition.GE) goto B91;
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        // cmp x20, x22
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B86;

    B89:
        UnresolvedCall();

    B26:
        _ = MasterHonor.ExistsLevels;
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x24 == 0) goto B45;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B45;

    B29:
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B89;

    B55:
        TailCall(Sekai.Honor.UIPartsLiveMasterHonorLevel.SetActive);

    B91:
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        TailCall(UnityEngine.GameObject.SetActive);

    B36:
        if (x8 == 0) goto B89;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B39:
        if (w8 == 0) goto B62;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        TailCall(CP.LogUtility.LogError);

    B45:
        MasterHonor.IsLiveMasterHonor(/* … */);
        if (w8 == 0) goto B56;
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B89;
        CallIndirect(x9);
        if (w0 == 0) goto B52;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B89;
        Honor.UIPartsLiveMasterHonorLevel.SetScrollTexture(/* … */);

    B52:
        if (x0 == 0) goto B89;
        Honor.UIPartsLiveMasterHonorLevel.Setup(/* … */);
        if (x0 == 0) goto B89;
        goto B55;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B56:
        if (x0 == 0) goto B89;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B89;
        TailCall(Sekai.UIPartsHonorLevel.SetValue);
    }

    public bool get_Enabled()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsLoading()
    {
        // cmp x8, #0
        return Result();
    }

    public MasterHonor get_MasterData()
    {
        return Result();
    }

    public GameObject get_Obj()
    {
        TailCall(UnityEngine.Component.get_gameObject);
    }

    public Vector2 get_SizeDelta()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B5:
        UnresolvedCall();
    }

    public HonorType get_Type()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        goto B65;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B66;
        CallIndirect(x9);
        if (x0 == 0) goto B66;
        CallIndirect(x9);
        if (x0 == 0) goto B66;
        UIPartsHonorLevel.set_Color(/* … */);
        if (x0 == 0) goto B66;
        Honor.UIPartsLiveMasterHonorLevel.SetColor(/* … */);
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;

    B31:
        if (w9 == 0) goto B43;

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B65;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B66;
        CallIndirect(x9);
        if (x0 == 0) goto B66;
        CallIndirect(x9);
        if (x0 == 0) goto B66;
        UIPartsHonorLevel.set_Color(/* … */);
        if (x0 == 0) goto B66;
        Honor.UIPartsLiveMasterHonorLevel.SetColor(/* … */);
        if (w9 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B50;

    B36:
        if (w9 == 0) goto B54;

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B55;
        goto B65;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B40:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x20 == 0) goto B66;
        CallIndirect(x9);
        if (w9 != 0) goto B32;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x19 == 0) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B50:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x20 == 0) goto B66;
        CallIndirect(x9);
        if (w9 != 0) goto B37;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x19 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        if (w9 == 0) goto B64;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;

    B62:
        if (x0 == 0) goto B66;
        TailJumpIndirect(x2);

    B64:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B62;

    B65:
        return;

    B66:
        UnresolvedCall();
    }

}

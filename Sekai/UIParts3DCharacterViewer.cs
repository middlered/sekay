// Sekai.UIParts3DCharacterViewer
namespace Sekai;

class UIParts3DCharacterViewer
{
    public UIParts3DCharacterViewer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeCostumeParts(UnitType unitType, MasterCostume3DDataModel costume3D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        _ = MasterCostume3DDataModel.Id;
        if (x22 == 0) goto B26;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B21;
        _ = MasterCostume3DDataModel.CostumePartType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        goto B24;

    B11:
        _ = MasterCostume3DDataModel.CostumePartType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        goto B24;

    B17:
        _ = MasterCostume3DDataModel.CostumePartType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w8, w9
        if (ArmCondition.NE) goto B22;

    B21:
        return;

    B22:
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B24:
        UnresolvedCall();

    B25:
        TailCall(Sekai.UIParts3DCharacterViewer.CheckLoading);

    B26:
        UnresolvedCall();
    }

    public void ChangeCostumeParts(UnitType unitType, MasterCostume3DDataModel hairCostume, MasterCostume3DDataModel bodyCostume, MasterCostume3DDataModel accessoryCostume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCostume3DDataModel.Id;
        if (x24 == 0) goto B32;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        if (x22 != 0) goto B12;
        goto B21;

    B10:

    B11:
        if (x22 == 0) goto B21;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCostume3DDataModel.Id;
        if (x23 == 0) goto B32;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B21:
        if (x20 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCostume3DDataModel.Id;
        if (x22 == 0) goto B32;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.NE) goto B29;

    B27:
        if (w24 != 0) goto B31;
        return;

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();

    B31:
        TailCall(Sekai.UIParts3DCharacterViewer.CheckLoading);

    B32:
        UnresolvedCall();
    }

    private void CheckLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #2
        if (ArmCondition.LO) goto B12;
        // cmp w8, #2
        // ccmp w8, #4, #4, ne
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        goto B9;

    B12:
        UIParts3DViewerBase.StartDownload(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B11:
        UnresolvedCall();
    }

    protected override List<string> GetDownloadBundles()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LiveCharacterModelData.GetAssetBundleNames);

    B5:
        UnresolvedCall();
    }

    protected override bool InitializeStudio()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B46:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B7:
        return Result();

    B8:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B10:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B12:
        if (w8 == 0) goto B32;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B29;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B19:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B35;

    B21:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B23:
        if (w8 == 0) goto B43;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;

    B35:
        if (x0 == 0) goto B45;
        // cmp w11, w10
        if (ArmCondition.LO) goto B45;
        // cmp x9, x8
        if (ArmCondition.NE) goto B45;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        UIParts3DCharacterViewer.SetTextureSizeRefToParent(/* … */);
        if (x0 == 0) goto B45;

    B40:
        ModelRenderStudioBase.Initialize(/* … */);
        return Result();

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B45:
        UnresolvedCall();
    }

    private void OnChangeModelFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x20 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w8, w9
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UIParts3DViewerBase.StartDownload(/* … */);
        return;

    B28:
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B13:
        return;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B15:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w9 == 0) goto B33;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;
        goto B21;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B21:
        if (x8 == 0) goto B23;
        // cmp w12, w11
        if (ArmCondition.HS) goto B24;

    B23:
        goto B25;

    B24:
        // cmp x10, x9

    B25:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    protected override void OnFailureDownload(AssetManager.BundleElement element)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (x9 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();

    B17:
        UIParts3DViewerBase.StartDownload(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnSuccessDownload(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x9 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UIParts3DViewerBase.StartDownload(/* … */);

    B11:
        return;

    B22:
        CallIndirect(x9);
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B16;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        // cmp w11, w10
        if (ArmCondition.LO) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        CharacterModelRenderStudio.ChangeModel(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void PlayMotion(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B10;
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.CharacterModelRenderStudio.PlayMotion);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void PlaySystemVoice(string voiceFileName, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.CharacterModelRenderStudio.PlaySystemVoice);
    }

    private void SetTextureSizeRefToParent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B20:
        _ = UnityEngine.Component.transform;
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        if (x20 == 0) goto B19;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B19;
        // fcmp s0, s1
        ModelRenderStudioBase.SetTextureSize(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void SetupCurrentEquipCostume(int characterId, UnitType unitType, int bodyLiveCostumeId, int hairLiveCostumeId, int accessoryLiveCostumeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        EventSystemGestureListener.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<LiveCharacterModelData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        goto B8;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.EQ) goto B8;

    B7:
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;

    B8:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B15:
        TailCall(Sekai.UIParts3DViewerBase.StartDownload);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    public float get_CameraOffsetPosition()
    {
        return Result();
    }

    public bool get_Hold()
    {
        return Result();
    }

    public void set_CameraOffsetPosition(float value)
    {
        return;
    }

    public void set_Hold(bool value)
    {
        return;
    }

}

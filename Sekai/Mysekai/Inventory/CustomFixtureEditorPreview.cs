// Sekai.Mysekai.Inventory.CustomFixtureEditorPreview
namespace Sekai.Mysekai.Inventory;

class CustomFixtureEditorPreview
{
    public CustomFixtureEditorPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalcPreviewScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B7;
        _ = Mysekai.Object3DPreview.PreviewSize;
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool CanRotateAttachedFixture(MasterMysekaiCustomFixture mysekaiCustomFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B9;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        // tst w8, #0xfffffffd
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask<GameObject> CreateBondsHonorModel(int resourceId, int honorLevel, int wordID, HonorViewType viewType, CancellationToken token)
    {
        // Async MoveNext: 960 bytes, 44 blocks, 13 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomBondsHonorFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Generated implementations: 2, 1052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GameObject> CreateCollectionPenlightModel(int resourceId, MysekaiCustomFixtureOrnamentType fixtureOrnamentType, CancellationToken ct)
    {
        // Async MoveNext: 2256 bytes, 128 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CustomProfile.MasterResource.get_CustomProfileResourceCollectionType x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x2
        // Async call: Sekai.MasterDataManager.get_CustomProfileResourcesTable x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Enum.ToString x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Generated implementations: 3, 2384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GameObject> CreateHonorModel(int resourceId, int honorLevel, int missionProgress, int honorBackgroundId = 0, int honorWordId = 0, CancellationToken token)
    {
        // Async MoveNext: 968 bytes, 44 blocks, 13 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomHonorFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GameObject> CreateMusicRecordModel(MysekaiMusicRecordModel recordModel, CancellationToken ct)
    {
        // Async MoveNext: 992 bytes, 50 blocks, 15 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomRecordJacketFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Generated implementations: 2, 1084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<GameObject> CreatePhotoModel(string texPath, int photoSeq, int photoFilmId, CancellationToken token)
    {
        // Async MoveNext: 948 bytes, 44 blocks, 13 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateCustomPhotoFixtureAsync x1
        // Async call: Sekai.Mysekai.MysekaiUniqueID..ctor x1
        // Generated implementations: 2, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnChangedConvertCount(int count)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach);

    B5:
        UnresolvedCall();
    }

    private void OnClickApplyButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        Mysekai.Inventory.CustomFixtureEditorPreview.SetFixtureSelectorEventData(/* … */);
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;

    B3:
        ScreenManager.HideBackground(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
        Mysekai.Inventory.CustomFixtureEditorPreview.SetFixtureSelectorEventData(/* … */);
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void Release()
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureController.Dispose(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.Object3DPreview.Release);

    B4:
        UnresolvedCall();
    }

    private void RotateAttachedFixture(int angle)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FixtureController.RotateCustomFixtureAttach);

    B5:
        UnresolvedCall();
    }

    private FixtureSelectorEventData SetFixtureSelectorEventData()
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
        // cmp w8, #0x20
        if (ArmCondition.LE) goto B8;
        // cmp w8, #0x2c
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #0x2f
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B36;
        if (x0 != 0) goto B28;
        goto B36;

    B8:
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #0x20
        if (ArmCondition.NE) goto B12;
        if (x0 != 0) goto B28;
        goto B36;

    B12:
        if (x8 == 0) goto B36;
        if (x0 != 0) goto B28;
        goto B36;

    B15:
        if (x8 == 0) goto B47;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B54;

    B47:
        if (x0 != 0) goto B28;
        goto B36;

    B19:
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B36;
        if (x8 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B36;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;

    B28:
        _ = Mysekai.FixtureController.FixtureId;
        if (x0 == 0) goto B36;
        _ = Mysekai.FixtureController.ColorId;
        if (x0 == 0) goto B36;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        // cmp w20, #0x20
        CallConstructor<Mysekai.FixtureSelectorEventData>(/* … */);
        if (x19 == 0) goto B36;
        return Result();

    B54:
        if (x0 != 0) goto B28;

    B36:
        UnresolvedCall();
    }

    private UniTask SetModel(ResourceType resourceType, CancellationToken ct)
    {
        // Async MoveNext: 3588 bytes, 212 blocks, 69 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.CalcPreviewScale x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.CreateBondsHonorModel x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.CreateCollectionPenlightModel x2
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.CreateHonorModel x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.CreateMusicRecordModel x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.CreatePhotoModel x1
        // Async call: Sekai.Mysekai.Object3DPreview.Setup x1
        // Async call: Sekai.UserDataManager.GetHonorMissionMap x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 3600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(object obj, MasterMysekaiCustomFixture masterCustomFixture, ResourceType resourceType, Action<FixtureSelectorEventData> callBack, bool isAllowedToSetup, CancellationToken ct)
    {
        // Async MoveNext: 1652 bytes, 105 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterFixture x2
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.SetupApplyButton x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.SetupEmpty x1
        // Async call: Sekai.Mysekai.Inventory.CustomFixtureEditorPreview.SetupSelectSlider x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupApplyButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B10;
        goto B17;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B17;

    B10:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.Object3DPreview.Release(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.Object3DPreview.HideLoadingCircle);

    B17:
        UnresolvedCall();
    }

    private void SetupSelectSlider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}

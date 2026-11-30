// Sekai.Mysekai.FixtureFactory
namespace Sekai.Mysekai;

class FixtureFactory
{
    static FixtureFactory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    private static bool CanCreateCraftBox(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B15;

    B6:
        if (w8 == 0) goto B9;
        Mysekai.MysekaiFixtureUtility.IsCraftTool(/* … */);
        if (w0 == 0) goto B15;
        goto B10;

    B9:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCraftTool(/* … */);
        if (w0 == 0) goto B15;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        // cmn w9, #3
        if (ArmCondition.HI) goto B16;
        // cmp w8, #3
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        return Result();

    B15:
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static FixtureController CreateAttachFixture(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiCustomFixtureAttachName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B18;

    B9:
        TailCall(Sekai.Mysekai.FixtureFactory.LoadFixture);

    B10:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        goto B9;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B23:
        UnresolvedCall();
    }

    public static void CreateBlockFixtureViewManager(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.Object.Instantiate<object>);
    }

    public static UniTask<FixtureController> CreateCanvasFixtureAsync(int fixtureId, string assetBundleName, int cardId, bool isTraining, CancellationToken token)
    {
        // Async MoveNext: 1876 bytes, 94 blocks, 36 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.ApiData.MasterMysekaiCustomFixture..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureCanvasBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<FixtureController> CreateCanvasSampleFixtureAsync(string assetBundleName, CancellationToken token)
    {
        // Async MoveNext: 1084 bytes, 63 blocks, 21 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateAttachFixture x6
        // Async call: System.Text.RegularExpressions.Regex.IsMatch x6
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public static UniTask<FixtureController> CreateCustomBondsHonorFixtureAsync(int customFixtureId, int bondsHonorMasterId, HonorViewType viewType, int honorLevel, int bondsHonorWordId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 1668 bytes, 84 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.CustomFixtureBondsHonorBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustom x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Generated implementations: 2, 1760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<FixtureController> CreateCustomFixtureAsync(int customFixtureId, int resourceId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, int attachFixtureAngle = 0, CancellationToken token)
    {
        // Async MoveNext: 2412 bytes, 108 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.CustomFixtureAcryicStandBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureCanBadgeBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureKeyholderBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixturePenlightBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureSilverTapeBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureStickerBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureTapestryBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureTicketHolderBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureTowelBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustom x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Generated implementations: 2, 2504 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<FixtureController> CreateCustomFixtureSampleAsync(int customFixtureId, CancellationToken token)
    {
        // Async MoveNext: 1900 bytes, 90 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.CustomFixtureCollectionSampleBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureHonorSampleBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixturePhotoSampleBuilder..ctor x1
        // Async call: Sekai.Mysekai.CustomFixtureRecordJacketSampleBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Generated implementations: 2, 1992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public static UniTask<FixtureController> CreateCustomHonorFixtureAsync(int customFixtureId, int honorMasterId, int honorLevel, int missionProgress, MysekaiUniqueID uid, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 1664 bytes, 84 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.CustomFixtureHonorBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustom x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Generated implementations: 2, 1756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<FixtureController> CreateCustomPhotoFixtureAsync(int customFixtureId, string texturePath, int photoSeq, int photoFilmId, MysekaiUniqueID uid, MysekaiLayoutType layoutType, CancellationToken token)
    {
        // Async MoveNext: 1708 bytes, 89 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.CustomFixturePhotoBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustom x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Generated implementations: 2, 1800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        return Result();
    }

    public static UniTask<FixtureController> CreateCustomRecordJacketFixtureAsync(int customFixtureId, string jacketFileName, int resourceID, MysekaiUniqueID uid, MysekaiLayoutType layoutType, Nullable<int> musicAssetVariantId, CancellationToken token)
    {
        // Async MoveNext: 1720 bytes, 90 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCustomFixture x1
        // Async call: Sekai.Mysekai.CustomFixtureRecordJacketBuilder..ctor x1
        // Async call: Sekai.Mysekai.FixtureController.SetMusicAssetVariantId x1
        // Async call: Sekai.Mysekai.FixtureController.SetupCustom x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        // Generated implementations: 2, 1812 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        return Result();
    }

    public static UniTask<FixtureController> CreateDummyFixtureAsync(int fixtureId, int colorId)
    {
        // Async MoveNext: 1716 bytes, 83 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureController.SetColorId x1
        // Async call: Sekai.Mysekai.FixtureFactory.LoadFixture x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x2
        // Generated implementations: 2, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static FixtureController CreateFixture(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x21 == 0) goto B9;
        AssetManager.LoadAssetBundle(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.Mysekai.FixtureFactory.LoadFixture);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static UniTask<FixtureController> CreateFixtureAsync(MasterMysekaiFixture master, string assetBundleName, CancellationToken cancellationToken)
    {
        // Async MoveNext: 860 bytes, 34 blocks, 10 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.Mysekai.FixtureFactory.LoadFixture x1
        // Async call: System.String.Concat x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        return Result();
    }

    public static UniTask<FixtureController> CreateFixtureAsync(int fixtureId, int colorId, CancellationToken cancellationToken, bool isPreviewFixture = false)
    {
        // Async MoveNext: 760 bytes, 24 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public static UniTask<FixtureController> CreateFixtureAsync(int fixtureId, int colorId, bool isUseCache, CancellationToken cancellationToken, bool isPreviewFixture = false)
    {
        // Async MoveNext: 3140 bytes, 177 blocks, 58 conditional branches.
        // Async call: CP.LogUtility.LogError x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownload x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.SetColorId x2
        // Async call: Sekai.Mysekai.FixtureFactory.CanCreateCraftBox x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureGateInSettingAsync x1
        // Async call: Sekai.Mysekai.FixtureFactory.GetCachedFixture x1
        // Async call: Sekai.Mysekai.FixtureFactory.LoadFixture x3
        // Async call: Sekai.Mysekai.FixtureModel.ClearStackFixtureUidList x1
        // Async call: Sekai.Mysekai.FixtureModel.ClearUnderFixtureUid x1
        // Async call: Sekai.Mysekai.FixtureView.SetDither x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.IsGateFixture x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x4
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public static UniTask<FixtureController> CreateFixtureAsyncNoColor(string assetBundleName, CancellationToken cancellationToken)
    {
        // Async MoveNext: 724 bytes, 24 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsync x1
        // Generated implementations: 2, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<FixtureController> CreateFixtureGateAsync(MysekaiGateModel mysekaiGateModel, CancellationToken cancellationToken)
    {
        // Async MoveNext: 740 bytes, 27 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<FixtureController> CreateFixtureGateAsync(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Async MoveNext: 736 bytes, 27 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureAsyncNoColor x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public static UniTask<FixtureController> CreateFixtureGateInSettingAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 736 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureGateAsync x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.GetGateModelInSetting x1
        // Generated implementations: 2, 828 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    private static FixtureController GetCachedFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsCustomFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.FixtureManager.GetCachedFixture(/* … */);
        if (x0 == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B11:
        if (w8 == 0) goto B18;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        goto B19;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B16:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B19:
        Mysekai.FixtureController.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        Mysekai.FixtureManager.RemoveCachedFixture(/* … */);
        return Result();

    B22:
        UnresolvedCall();
    }

    private static FixtureController LoadFixture(MasterMysekaiFixture master, AssetBundleLoader loader, string resourceName, bool isPreviewFixture = false)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B13;

    B4:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B6:
        if (w8 == 0) goto B26;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        TailCall(Sekai.Mysekai.FixtureController.CreateDummy);

    B12:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 != 0) goto B4;

    B13:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x19 == 0) goto B64;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.ScriptableObject.CreateInstance<object>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.D2Array<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        Mysekai.FixtureColorDataCollectionFactory.CreateByResourceName(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureController>(/* … */);
        if ((w25 & (1UL << 0)) == 0) goto B20;
        if (x20 != 0) goto B34;
        goto B58;

    B20:
        if (x20 == 0) goto B28;
        if (w8 == 0) goto B29;
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B33;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B28:
        goto B58;

    B29:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B39;

    B33:

    B34:
        if (w8 == 0) goto B40;

    B35:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 != 0) goto B41;

    B36:
        if (w8 == 0) goto B55;

    B37:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 != 0) goto B56;
        goto B58;

    B39:
        if (w8 != 0) goto B35;

    B40:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B36;

    B41:
        MysekaiFixtureId.op_Explicit(/* … */);
        AssetBundleLoader.LoadResources<object>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B46;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B54;
        goto B64;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B43;

    B46:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B48:
        if (w8 == 0) goto B62;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogError(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;

    B54:
        Mysekai.MysekaiFenceDrawManager.RegisterColorData(/* … */);
        if (w8 != 0) goto B37;

    B55:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B58;

    B56:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        Mysekai.MysekaiRoadDrawManager.RegisterColorData(/* … */);

    B58:
        if (x23 == 0) goto B64;
        Mysekai.FixtureController.Initialize(/* … */);
        Mysekai.FixtureController.SetVisible(/* … */);
        return Result();

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B64:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 10.
}

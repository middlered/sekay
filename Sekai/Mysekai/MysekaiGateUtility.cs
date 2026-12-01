// Sekai.Mysekai.MysekaiGateUtility
namespace Sekai.Mysekai;

class MysekaiGateUtility
{
    public MysekaiGateUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static bool CanSelectMysekaiGateForTutorial(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        // cmp w8, #0xf
        if (ArmCondition.GT) goto B17;
        // cmp w9, #2
        if (ArmCondition.LO) goto B5;
        // cmp w9, #2
        if (ArmCondition.HS) goto B19;
        // cmp w19, #3
        goto B10;

    B17:
        // cmp w9, #2
        if (ArmCondition.LO) goto B8;
        // cmp w9, #2
        if (ArmCondition.HS) goto B20;
        // cmp w19, #5
        goto B10;

    B5:
        // cmp w19, #6
        goto B10;

    B8:
        // cmp w19, #4
        goto B10;

    B19:
        // cmp w8, #6
        if (ArmCondition.NE) goto B11;
        // cmp w19, #2

    B10:

    B11:
        return Result();

    B20:
        // cmp w8, #0x18
        if (ArmCondition.NE) goto B11;
        return Result();

    B13:
        UnresolvedCall();
    }

    public static UniTask ChangeGateAction(CancellationToken ct)
    {
        // Async MoveNext: 1632 bytes, 100 blocks, 42 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.ChangeGate x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static MysekaiGateInvitationListCell.ViewData CreateInvitationListCellViewData(MysekaiGateModel settingMysekaiGateModel, MysekaiItemModel selectedMysekaiItemModel, MysekaiItemModel mysekaiItemModel, Action onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        _ = Mysekai.MysekaiGateModel.InInvitation;
        if (x20 == 0) goto B6;
        if (x21 == 0) goto B6;
        // cmp w9, w10
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateInvitationListCell.ViewData>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static MysekaiGateDetailDialogViewDataModel CreateMysekaiGateDetailDialogViewDataModel(MysekaiGateModel mysekaiGateModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMysekaiGateLargeThumbnailName(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateDetailDialogViewDataModel>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiGateInvitationDetailInfoViewDataModel CreateMysekaiGateInvitationDetailInfoViewDataModel(MysekaiGateModel settingMysekaiGateModel, MysekaiItemModel selectedMysekaiItemModel, Action<MysekaiGateModel, MysekaiItemModel> onDecide)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMysekaiItemPreview(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Mysekai.MysekaiGateModel.InInvitation;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B11;

    B9:
        if (x0 == 0) goto B12;
        _ = Mysekai.MysekaiGateModel.InInvitation;
        UnresolvedCall();

    B11:
        CallConstructor<Mysekai.MysekaiGateInvitationDetailInfoViewDataModel>(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static MysekaiGateModel CreateMysekaiGateModel(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateModel>(/* … */);
        return Result();
    }

    public static MysekaiGateModel CreateMysekaiGateModel(UserMysekaiGate userMysekaiGate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateModel>(/* … */);
        return Result();
    }

    public static MysekaiGateModel CreateMysekaiGateModel(int mysekaiGateId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateModel>(/* … */);
        return Result();
    }

    public static MysekaiGateShuffleDetailInfoViewDataModel CreateMysekaiGateShuffleDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, Action<MysekaiGateModel> onSetupGate, Action<MysekaiGateModel> onShowDetailGate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateShuffleDetailInfoViewDataModel>(/* … */);
        return Result();
    }

    public static MysekaiGateSkinDetailInfoViewDataModel CreateMysekaiGateSkinDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, MysekaiGateSkinModel mysekaiGateSkinModel, Action<MysekaiGateSkinModel> onReleaseGateSkin, Action<MysekaiGateSkinModel> onChangeGateSkin)
    {
        // Generated implementations: 1, 148 bytes total.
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
        if (x20 == 0) goto B26;
        if (x23 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x24 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        // cmp w8, #7
        if (ArmCondition.NE) goto B28;
        if (x22 == 0) goto B26;
        goto B34;

    B28:
        if (x22 == 0) goto B26;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        goto B33;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateModel>(/* … */);
        if (x27 == 0) goto B23;
        goto B32;

    B23:

    B32:
        System.String.Format(/* … */);

    B33:

    B34:
        UnresolvedCall();
        // cmp w27, w28
        CallConstructor<Mysekai.MysekaiGateSkinDetailInfoViewDataModel>(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public static MysekaiGateSkinModel CreateMysekaiGateSkinModel(int mysekaiGateSkinId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateSkinModel>(/* … */);
        return Result();
    }

    public static MysekaiGateSkinModel[] CreateMysekaiGateSkinModelArray(MysekaiGateModel mysekaiGateModel)
    {
        // Generated implementations: 1, 112 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        Mysekai.MysekaiGateModel.GetDefaultGateSkinModel(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMysekaiGateSkins(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x1 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B12:
        UnresolvedCall();
    }

    public static MysekaiGateUnitDetailInfoViewDataModel CreateMysekaiGateUnitDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, Action<MysekaiGateModel> onLevelUpGate, Action<MysekaiGateModel> onSetupGate, Action<MysekaiGateModel> onShowDetailGate)
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x24 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateUnitDetailInfoViewDataModel>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private static MysekaiGateSkinListCell.ViewData CreateSKinListCellViewData(MysekaiGateModel selectedMysekaiGateModel, MysekaiGateSkinModel selectedMysekaiGateSkinModel, MysekaiGateSkinModel mysekaiGateSkinModel, Action<MysekaiGateSkinModel> onSelected)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        if (x19 == 0) goto B11;
        // cmp w10, #7
        if (ArmCondition.NE) goto B8;
        goto B9;

    B8:
        // cmp w10, w11

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B11;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetMysekaiGateThumbnailName(/* … */);
        if (x8 == 0) goto B11;
        // cmp w24, w28
        // cmp w24, w26
        UnresolvedCall();
        // cmp w27, #0
        CallConstructor<Mysekai.MysekaiGateSkinListCell.ViewData>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static MysekaiGateSkinListCell.ViewData[] CreateSKinListCellViewDataArray(MysekaiGateModel selectedMysekaiGateModel, MysekaiGateSkinModel selectedMysekaiGateSkinModel, Action<MysekaiGateSkinModel> onSelected)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.CreateMysekaiGateSkinModelArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static MysekaiGateShuffleListCell.ViewData[] CreateShuffleListCellViewDataArray(int defaultGateId, Action<int> onSelected)
    {
        // Generated implementations: 3, 432 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMysekaiGates(/* … */);
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B20:
        UnresolvedCall();
    }

    public static MysekaiGateTabListCell.ViewData[] CreateTabListCellViewDataArray()
    {
        // Generated implementations: 1, 120 bytes total.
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
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Enum.GetValues(/* … */);
        if (w8 == 0) goto B29;
        if (x19 == 0) goto B30;

    B27:
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x0 != 0) goto B33;
        goto B21;

    B29:
        UnresolvedCall();
        if (x19 != 0) goto B27;

    B30:
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (w8 != 0) goto B32;

    B15:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B33;

    B17:

    B33:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B14:
        if (w8 != 0) goto B32;
        goto B15;

    B21:
        UnresolvedCall();
    }

    public static MysekaiGateUnitListCell.ViewData[] CreateUnitListCellViewDataArray(int defaultGateId, Action<int> onSelected)
    {
        // Generated implementations: 3, 404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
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

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMysekaiGates(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static MysekaiGateUnitListCell.ViewData[] CreateUnitListCellViewDataArrayForTutorial(int defaultGateId, Action<int> onSelected)
    {
        // Generated implementations: 3, 404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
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

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMysekaiGates(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private static void DisposeAllVisitingNPC()
    {
        // Generated implementations: 1, 24 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B28;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B26;
        goto B28;

    B25:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;

    B26:
        Mysekai.Timeline.FixtureTimelineDataStore.ClearNpcFixtureTimelineAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        TailCall(Sekai.Mysekai.AvatarDataStore.DisposeNPCAll);

    B28:
        UnresolvedCall();
    }

    public static UniTask ExecuteChangeGateProcessAsync(List<UserMysekaiCharacterTalkWithReadHistory> mysekaiCharacterTalkIds, List<UserMysekaiGateCharacter> userMysekaiGateCharacters, CancellationToken ct)
    {
        // Async MoveNext: 1960 bytes, 114 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.DisposeAllVisitingNPC x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.FadeInLayer x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.FadeOutLayer x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.StartCharacterAppearanceAsync x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.TryShowGoHomeCutSceneAsync x1
        // Async call: Sekai.ScreenManager.ChangeUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1972 bytes total.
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

    public static UniTask<bool> ExecuteMysekaiGateReserveCancelApiAsync()
    {
        // Async MoveNext: 1096 bytes, 59 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateReserveCancelService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateReserveCancelService.ExecuteAsync x1
        // Generated implementations: 2, 1188 bytes total.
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
        return Result();
    }

    public static UniTask<ValueTuple<bool, UserMysekaiGateCharacterVisitResponse>> ExecutePostUserMysekaiGateChangeApi(MysekaiGateModel mysekaiGateModel, CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 38 blocks, 11 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateChangeService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateChangeService.ExecuteAsync x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1052 bytes total.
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

    public static UniTask<bool> ExecutePostUserMysekaiGateLevelUpApi(MysekaiGateModel mysekaiGateModel)
    {
        // Async MoveNext: 1104 bytes, 60 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateLevelUpService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateLevelUpService.Execute x1
        // Generated implementations: 2, 1196 bytes total.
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
        return Result();
    }

    public static UniTask<UserMysekaiGateCharacterVisitResponse> ExecutePostUserMysekaiGateReserveApi(int gameCharacterUnitId)
    {
        // Async MoveNext: 936 bytes, 37 blocks, 11 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateReserveService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateReserveService.Execute x1
        // Generated implementations: 2, 1028 bytes total.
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
        return Result();
    }

    public static UniTask ExecutePostUserMysekaiGateSkinCreateApi(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Async MoveNext: 1184 bytes, 68 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateSkinCreateService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateSkinCreateService.Execute x1
        // Generated implementations: 2, 1196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ExecutePutUserMysekaiGateSkinChangeApi(MysekaiGateSkinModel mysekaiGateSkinModel)
    {
        // Async MoveNext: 1184 bytes, 68 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateSkinChangeService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateSkinChangeService.Execute x1
        // Generated implementations: 2, 1196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void FadeInLayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.FadeInLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.FadeInLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.FadeInLayer);

    B9:
        UnresolvedCall();
    }

    public static void FadeOutLayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.FadeOutLayer);

    B9:
        UnresolvedCall();
    }

    public static TimeSpan GetChangeGateWaitingTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.TimestampToDateTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.DateTime.AddHours(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        return Result();

    B12:
        if (w8 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

    public static int GetCharacterReservationIntervalDay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;

    B3:
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.TimeSpan.FromHours(/* … */);
        _ = System.TimeSpan.Days;
        return Result();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    public static int GetCharacterReservationIntervalHour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterConfigToInt);

    B4:
        UnresolvedCall();
    }

    public static Dictionary<int, float> GetCharacterVisitCountRateDictionary(int mysekaiGateId, int gateLevel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiGateLevel(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiGateCharacterVisitCountRate(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate.get_CharacterVisitCountRateDictionary);

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static int GetGateChangeIntervalDay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;

    B3:
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.TimeSpan.FromHours(/* … */);
        _ = System.TimeSpan.Days;
        return Result();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    public static int GetGateChangeIntervalHour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterConfigToInt);

    B4:
        UnresolvedCall();
    }

    public static MysekaiGateModel GetGateModelInSetting()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B8;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B27;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.MysekaiMultiplayController.UserMysekaiGateData;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateModel>(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 != 0) goto B3;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B30;
        if (x20 != 0) goto B31;
        goto B13;

    B30:
        UnresolvedCall();
        if (x20 != 0) goto B31;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateModel>(/* … */);
        return Result();

    B35:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static string GetPostImageName(UnitType unitType, MysekaiGateViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnitUtility.GetImageRuleName(/* … */);
        TailCall(System.String.Format);
    }

    public static float GetPowerBonusRate(int mysekaiGateId, int gateLevel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiGateLevel(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static TimeSpan GetReserveWaitingTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.DateTime.AddHours(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        return Result();

    B10:
        if (w8 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public static Dictionary<int, float> GetShuffleGateCharacterVisitCountRateDictionary()
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMysekaiGates(/* … */);
        if (w8 == 0) goto B11;
        if (x1 == 0) goto B12;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B17;

    B11:
        UnresolvedCall();
        if (x1 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B6;

    B15:
        UnresolvedCall();

    B16:

    B17:
        CallIndirect(x9);
        if (x21 != 0) goto B21;
        goto B40;

    B19:
        // cmp w8, w20
        if (ArmCondition.GT) goto B39;

    B20:
        if (x21 == 0) goto B40;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B58;
        if (x0 == 0) goto B56;
        UserDataManager.GetUserMysekaiGateById(/* … */);
        if (x0 != 0) goto B19;
        // cmp w8, w20
        if (ArmCondition.LE) goto B20;

    B39:
        if (x21 != 0) goto B21;

    B40:
        UnresolvedCall();
        goto B59;

    B41:
        if (x22 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x21 != 0) goto B60;
        // cmp w24, #7
        if (ArmCondition.EQ) goto B52;
        if (w24 != 0) goto B55;

    B52:
        if (w19 == 0) goto B54;
        Mysekai.MysekaiGateUtility.GetCharacterVisitCountRateDictionary(/* … */);
        goto B55;

    B54:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B55:
        return Result();

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B42;
        goto B49;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetTabListCellName(MysekaiGateViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B3;
        if (w19 != 0) goto B6;
        if (w8 != 0) goto B4;
        goto B5;

    B3:
        if (w8 == 0) goto B5;

    B4:
        TailCall(Sekai.WordingManager.Get);

    B5:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int[] GetVisitingGameCharacterUnitIdList(int mysekaiGateId)
    {
        // Generated implementations: 2, 32 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMysekaiGateCharacterLottery(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    public static bool IsAllowedToChangeGate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B3:
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B13:
        Mysekai.MysekaiGateUtility.GetChangeGateWaitingTime(/* … */);
        if (w9 == 0) goto B15;
        TailCall(System.TimeSpan.op_LessThanOrEqual);

    B15:
        UnresolvedCall();
        TailCall(System.TimeSpan.op_LessThanOrEqual);
    }

    public static bool IsAllowedToReserve()
    {
        // Generated implementations: 2, 48 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetUserMysekaiGateCharacter(/* … */);
        if (x0 == 0) goto B33;
        if (w9 == 0) goto B29;
        if (x19 == 0) goto B30;

    B28:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B21:
        return Result();

    B29:
        UnresolvedCall();
        if (x19 != 0) goto B28;

    B30:
        if (w10 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B33:
        Mysekai.MysekaiGateUtility.GetReserveWaitingTime(/* … */);
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.TimeSpan.op_LessThanOrEqual(/* … */);
        return Result();

    B25:
        UnresolvedCall();
    }

    public static bool IsShuffleGate(MasterMysekaiGate masterMysekaiGate)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool IsValidInvitation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass);

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass);
    }

    public static bool IsVisitingCharacterFromGate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    private static UniTask OnEndGoHomeCutScene()
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        Mysekai.MysekaiGateUtility.DisposeAllVisitingNPC(/* … */);
        if (w8 == 0) goto B11;

    B10:
        return Result();

    B19:
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.DisposeAllVisitingNPC(/* … */);
        if (w8 != 0) goto B10;

    B11:
        UnresolvedCall();
        return Result();
    }

    private static UniTask OnStartCutSceneAsync(int targetCharacterId)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B56;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B56:
        UnresolvedCall();
        goto B57;

    B10:

    B57:
        CallIndirect(x9);

    B12:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        Mysekai.NPCAvatarPresenter.HideAndCancelObjective(/* … */);
        goto B12;

    B29:
        if (x20 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x19 != 0) goto B46;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B30;
        goto B37;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowCancelInvitationCompleteDialog()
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
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    public static void ShowCancelInvitationConfirmDialog(int characterUnitId, Action onClickOK, Action onClickCancel)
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

    B2:
        CharacterUtility.GetMasterCharacterId(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B9:
        if (w8 == 0) goto B25;
        UnresolvedCall();
        if (x19 == 0) goto B24;
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowNotCancelInvitationExpiredPassDialog(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void ShowNotInvitationExpiredPassDialog(Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static UniTask ShowSendInvitationCompletedDialog(int gameCharacterUnitId)
    {
        // Async MoveNext: 1268 bytes, 69 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.MysekaiGateSendInvitationCompletedDialog.Setup x1
        // Async call: Sekai.Mysekai.MysekaiGateSendInvitationCompletedViewDataModel..ctor x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowSendInvitationConfirmDialog(int characterUnitId, Action onClickOK, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B22;
        goto B19;

    B4:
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
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B22:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        CharacterUtility.GetMasterCharacterId(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 != 0) goto B13;
        goto B21;

    B11:
        if (x20 == 0) goto B19;

    B13:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.GetCharacterReservationIntervalDay(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (x19 == 0) goto B19;
        Common2ButtonDialog.SetWordingText(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask ShowSendInvitationDialog(int gameCharacterUnitId, MysekaiGateViewType viewType)
    {
        // Async MoveNext: 1640 bytes, 90 blocks, 38 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleUtility.LoadGameObject x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.Mysekai.MysekaiGateSendInvitationSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask StartCharacterAppearanceAsync(List<UserMysekaiCharacterTalkWithReadHistory> mysekaiCharacterTalkIds, List<UserMysekaiGateCharacter> userMysekaiGateCharacters, CancellationToken ct)
    {
        // Async MoveNext: 1408 bytes, 83 blocks, 40 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiGateController..ctor x1
        // Async call: Sekai.Mysekai.MysekaiGateController.SetupNpcVisitingAsync x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.SetTalkList x1
        // Generated implementations: 2, 1420 bytes total.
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

    public static UniTask<bool> TryShowGoHomeCutSceneAsync(CancellationToken ct)
    {
        // Async MoveNext: 1592 bytes, 96 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCutScene x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.PlayAsync x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.DisposeAllVisitingNPC x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 3, 1692 bytes total.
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
        return Result();
    }

    public static UniTask TutorialExecutePostUserMysekaiGateChangeApi(int mysekaiGateId, CancellationToken ct)
    {
        // Async MoveNext: 1732 bytes, 88 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiGateModel..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateChangeService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiGateChangeService.ExecuteAsync x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.ChangeGate x1
        // Generated implementations: 2, 1744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}

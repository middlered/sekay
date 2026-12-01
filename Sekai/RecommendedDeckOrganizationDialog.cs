// Sekai.RecommendedDeckOrganizationDialog
namespace Sekai;

class RecommendedDeckOrganizationDialog
{
    public RecommendedDeckOrganizationDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        RecommendedDeckOrganizationDialog.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private static UnitType ConvertUnitType(RecommendedDeckOrganizationDialog.RecommendUnitType source)
    {
        // cmp w8, #5
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    private UniTask<List<RecommendedDeckOrganizationDialog.RecommendData>> CreateRecommendData()
    {
        // Async MoveNext: 2408 bytes, 159 blocks, 53 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CardUtility.GetFixtureBonusLimitRate x1
        // Async call: Sekai.CardUtility.GetTotalPower x1
        // Async call: Sekai.CardUtility.GetUserCard x1
        // Async call: Sekai.EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard x1
        // Async call: Sekai.EventUtility.GetDisplayableMasterEvent x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacter x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacterUnit x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 2, 2500 bytes total.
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
        return Result();
    }

    private UniTask<List<RecommendedDeckOrganizationDialog.RecommendData>> GetBestMembersAsync(List<RecommendedDeckOrganizationDialog.RecommendData> entries, RecommendedDeckOrganizationDialog.RecommendUnitType recommendUnitType, RecommendedDeckOrganizationDialog.RecommendAttributeType recommendAttributeType, HashSet<int> ignoreCharacterId)
    {
        // Async MoveNext: 3192 bytes, 165 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x5
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x6
        // Generated implementations: 11, 4052 bytes total.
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

    private CardUtility.MultiUnitBonusEvaluation GetMultiUnitBonusEvaluation()
    {
        // cmp w8, #7
        // ccmp w8, #0, #4, ne
        return Result();
    }

    private void Initialize()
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

    B2:
        _ = EventUtility.ExistsDisplayableEvent;
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B15;
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterEventDeckBonusList(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B17;
        if (x1 != 0) goto B19;
        goto B10;

    B17:
        UnresolvedCall();
        if (x1 != 0) goto B19;

    B10:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnAttributeSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.IntExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B4;

    B4:
        return;
    }

    protected override void OnClickOK()
    {
        // Async MoveNext: 6456 bytes, 382 blocks, 131 conditional branches.
        // Async call: Sekai.DialogBase.Close x1
        // Async call: Sekai.RecommendedDeckOrganizationDialog.CreateRecommendData x1
        // Async call: Sekai.RecommendedDeckOrganizationDialog.GetBestMembersAsync x4
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x10
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x6
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x13
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x7
        // Async call: System.Object..ctor x2
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x4
        // Generated implementations: 13, 7492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnUnitSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.IntExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B4;

    B4:
        return;
    }

    public void Setup(int cardId, Action<HashSet<int>> onCardChangeAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B9;
        goto B11;

    B7:
        if (x0 == 0) goto B11;
        UIPartsCheckBox.SetEnableToggle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B9:
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B11:
        UnresolvedCall();
    }

    private bool get_IsDisplayableEvent()
    {
        TailCall(Sekai.EventUtility.get_ExistsDisplayableEvent);
    }

    // Generated implementations without a unique parent method: 1.
}

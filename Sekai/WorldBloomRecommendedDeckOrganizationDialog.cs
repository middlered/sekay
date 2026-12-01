// Sekai.WorldBloomRecommendedDeckOrganizationDialog
namespace Sekai;

class WorldBloomRecommendedDeckOrganizationDialog
{
    public WorldBloomRecommendedDeckOrganizationDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        _ = EventUtility.ExistsDisplayableEvent;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B7;
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private static UnitType ConvertUnitType(WorldBloomRecommendedDeckOrganizationDialog.RecommendUnitType source)
    {
        // cmp w8, #5
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    private WorldBloomRecommendedDeckOrganizationDialog.RecommendData CreateLeaderRecommendData()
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B20;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #7
        // ccmp w8, #0, #4, ne
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CardUtility.GetTotalPower(/* … */);
        if (w20 != 0) goto B14;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B20;
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x0 == 0) goto B18;
        EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard(/* … */);
        // cmp w0, #0
        goto B19;

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private UniTask<List<WorldBloomRecommendedDeckOrganizationDialog.RecommendData>> CreateRecommendData()
    {
        // Async MoveNext: 2544 bytes, 173 blocks, 59 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x4
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CardUtility.GetFixtureBonusLimitRate x1
        // Async call: Sekai.CardUtility.GetTotalPower x1
        // Async call: Sekai.CardUtility.GetUserCard x1
        // Async call: Sekai.EventLiveResult.EventResultScoreBonusCalculator.GetHonorBonusRate x1
        // Async call: Sekai.EventLiveResult.EventResultScoreBonusCalculator.TryCalcBonusRateByCard x1
        // Async call: Sekai.EventUtility.GetDisplayableMasterEvent x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacter x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacterUnit x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 2, 2636 bytes total.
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

    private UniTask<WorldBloomRecommendedDeckOrganizationDialog.RecommendDeckData> GetBestMembers(WorldBloomRecommendedDeckOrganizationDialog.RecommendData[] bestAllAttributeMembers, WorldBloomRecommendedDeckOrganizationDialog.RecommendData[] bestAllMembers)
    {
        // Async MoveNext: 1744 bytes, 84 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.WorldBloomChapterUtility.GetDifferentTypeBonusRateByTypeCount x5
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.GetBestMembersBonusPairByTypeCount x6
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 4, 1956 bytes total.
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

    private UniTask<List<WorldBloomRecommendedDeckOrganizationDialog.RecommendData>> GetBestMembersAsync(List<WorldBloomRecommendedDeckOrganizationDialog.RecommendData> entries, WorldBloomRecommendedDeckOrganizationDialog.RecommendUnitType recommendUnitType, WorldBloomRecommendedDeckOrganizationDialog.RecommendAttributeType recommendAttributeType)
    {
        // Async MoveNext: 3412 bytes, 182 blocks, 61 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.ConvertUnitType x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass21_0..ctor x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass21_1..ctor x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass21_2..ctor x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass21_3..ctor x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass21_4..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x5
        // Generated implementations: 12, 4552 bytes total.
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

    private WorldBloomRecommendedDeckOrganizationDialog.RecommendDeckData GetBestMembersBonusPairByTypeCount(IEnumerable<WorldBloomRecommendedDeckOrganizationDialog.RecommendData> bestAllAttributeMembers, IEnumerable<WorldBloomRecommendedDeckOrganizationDialog.RecommendData> bestAllMembers, int attributeCount)
    {
        // Generated implementations: 3, 336 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        WorldBloomChapterUtility.GetDifferentTypeBonusRateByTypeCount(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
    }

    private CardUtility.MultiUnitBonusEvaluation GetMultiUnitBonusEvaluation()
    {
        // cmp w8, #7
        // ccmp w8, #0, #4, ne
        return Result();
    }

    private void Initialize()
    {
        _ = EventUtility.ExistsDisplayableEvent;
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomIndexToggleGroup.EnableToggle);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        // Async MoveNext: 10488 bytes, 623 blocks, 208 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x10
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>n__0 x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.CreateLeaderRecommendData x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.CreateRecommendData x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.GetBestMembers x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.GetBestMembersAsync x7
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass14_0..ctor x1
        // Async call: Sekai.WorldBloomRecommendedDeckOrganizationDialog.<>c__DisplayClass14_1..ctor x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x5
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x5
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x9
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x7
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x11
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 15, 12100 bytes total.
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

    public void Setup(int leaderCardId, Action<HashSet<int>> onCardChangeAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B9;
        // cmp w8, #0
        UIPartsCheckBox.SetEnableToggle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B9:
        UnresolvedCall();
    }

    private bool get_IsDisplayableEvent()
    {
        TailCall(Sekai.EventUtility.get_ExistsDisplayableEvent);
    }

    // Generated implementations without a unique parent method: 1.
}

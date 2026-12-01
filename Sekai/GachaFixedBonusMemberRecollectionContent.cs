// Sekai.GachaFixedBonusMemberRecollectionContent
namespace Sekai;

class GachaFixedBonusMemberRecollectionContent
{
    public GachaFixedBonusMemberRecollectionContent()
    {
        TailCall(Sekai.GachaMemberContent..ctor);
    }

    protected override UniTask CaseNormalGacha()
    {
        // Async MoveNext: 2800 bytes, 159 blocks, 65 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.All<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ApiData.MasterGachaBonusItemReceivableRewardGroup.get_GachaBonusRewardType x2
        // Async call: Sekai.MasterDataManager.GetMasterCardSupplyGroupByGroupId x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Format x1
        // Generated implementations: 5, 2972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CreateMemberCell()
    {
        // Async MoveNext: 1100 bytes, 61 blocks, 25 conditional branches.
        // Async call: Sekai.GachaFixedBonusMemberRecollectionContent.GetContentType x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CreateRecollectionRandomGachaCells()
    {
        // Async MoveNext: 1000 bytes, 61 blocks, 25 conditional branches.
        // Async call: Sekai.GachaFixedBonusMemberRecollectionContent.CreateMemberCell x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x2
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask CreateRecollectionSelectableGachaCells()
    {
        // Async MoveNext: 976 bytes, 58 blocks, 24 conditional branches.
        // Async call: Sekai.GachaFixedBonusMemberRecollectionContent.CreateMemberCell x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Generated implementations: 2, 988 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private GachaMemberContent.ContentType GetContentType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = ApiData.MasterGachaBonusItemReceivableRewardGroup.GachaBonusRewardType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #2
        if (ArmCondition.NE) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private List<MasterGachaDetail> GetTargetContentData(List<MasterGachaDetail> contentData)
    {
        // Generated implementations: 2, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    protected override List<MasterGachaDetail> GetTargetListCaseRecollectionGacha(List<MasterGachaDetail> origin)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = ApiData.MasterGachaBonusItemReceivableRewardGroup.GachaBonusRewardType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.GachaFixedBonusMemberRecollectionContent.GetTargetContentData);

    B6:
        TailCall(Sekai.GachaFixedBonusMemberRecollectionContent.GetTargetListCaseRecollectionSelectableGacha);

    B7:
        if (x0 == 0) goto B20;
        _ = ApiData.MasterGachaBonusItemReceivableRewardGroup.GachaBonusRewardType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    private List<MasterGachaDetail> GetTargetListCaseRecollectionRandomGacha(List<MasterGachaDetail> origin)
    {
        TailCall(Sekai.GachaFixedBonusMemberRecollectionContent.GetTargetContentData);
    }

    private List<MasterGachaDetail> GetTargetListCaseRecollectionSelectableGacha(List<MasterGachaDetail> origin)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        GachaFixedBonusMemberRecollectionContent.GetTargetContentData(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        GachaUtility.GetNextGachaBonusRewardSelectCard(/* … */);
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (ArmCondition.NE) goto B10;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        ApplicationLocalSettings.GetRecollectionGachaSelectedCardId(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public MasterGachaBonusItemReceivableRewardGroup get_RewardGroup()
    {
        return Result();
    }

    public void set_RewardGroup(MasterGachaBonusItemReceivableRewardGroup value)
    {
        TailCall(Unresolved);
    }

}

// Sekai.MasterGachaModel
namespace Sekai;

class MasterGachaModel
{
    private MasterGachaModel()
    {
        TailCall(System.Object..ctor);
    }

    public MasterGachaModel(MasterGacha masterGacha)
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0
        // cmp w9, #0
        _ = MasterGacha.IsTicketOnlyGacha;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        // cmp w8, #0
        if (ArmCondition.GT) goto B21;
        // cmp w9, #1
        if (ArmCondition.LT) goto B22;

    B21:
        if (w9 == 0) goto B27;

    B22:
        if (w8 != 0) goto B24;
        if (w8 == 0) goto B28;

    B24:
        // cmp w8, #0
        goto B29;

    B12:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(UnityEngine.Debug.LogError);

    B27:
        goto B29;

    B28:
        // cmp w8, #0

    B29:
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGachaBonusItemReceivableRewardGroupsByGroupId(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterRateChoiceGachaWishesByGroupId(/* … */);
        if (x0 == 0) goto B36;
        if (w9 == 0) goto B37;

    B34:
        if (x1 != 0) goto B41;
        goto B38;

    B36:
        UnresolvedCall();
        if (w9 != 0) goto B34;

    B37:
        UnresolvedCall();
        if (x1 != 0) goto B41;

    B38:
        if (w10 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B42:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static MasterGachaModel Dummy(MasterGacha masterGacha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public float GetGachaBonusLastPoint()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B16:
        return Result();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private MasterGachaModel.MemberSelectGachaType GetMemberSelectGachaType(MasterGacha gacha)
    {
        if (x1 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        // cmp w8, #0
        if (ArmCondition.GT) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B5;

    B4:
        if (w9 == 0) goto B10;

    B5:
        if (w8 != 0) goto B9;
        if (w8 != 0) goto B8;
        if (w8 == 0) goto B13;

    B8:
        if (w8 == 0) goto B11;

    B9:
        // cmp w8, #0
        return Result();

    B10:
        return Result();

    B11:
        if (w8 == 0) goto B9;
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool HasGachaBonusItemRewardByType(GachaBonusRewardType type)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool HasRandomItemBonus()
    {
        TailCall(Sekai.MasterGachaModel.HasGachaBonusItemRewardByType);
    }

    public bool HasSelectedCardBonus()
    {
        TailCall(Sekai.MasterGachaModel.HasGachaBonusItemRewardByType);
    }

    public bool SelectedCharacter()
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public string get_AssetbundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_DrawableGachaHour()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public long get_EndAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_ExistAnyGachaBonus()
    {
        return Result();
    }

    public bool get_ExistPrizeRewards()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_ExistsGachaBonus()
    {
        return Result();
    }

    public bool get_ExistsItemReceivableGachaBonus()
    {
        return Result();
    }

    public MasterGachaBehavior[] get_GachaBehaviors()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaBehavior[] get_GachaBehaviorsByGroupFilters()
    {
        return Result();
    }

    public int get_GachaBonusId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_GachaBonusItemReceivableRewardGroupId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaBonusItemReceivableRewardGroup[] get_GachaBonusItemReceivableRewardGroups()
    {
        return Result();
    }

    public List<MasterGachaCardRarityRate> get_GachaCardRarityRates()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_GachaCeilItemId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public List<MasterGachaDetail> get_GachaDetails()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_GachaFreebieGroupId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaInformation get_GachaInformation()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaPickup[] get_GachaPickups()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_GachaType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public DateTime get_GetEndAt()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsShowPeriod()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsTicketOnlyGacha()
    {
        return Result();
    }

    public MasterGacha get_MasterGacha()
    {
        return Result();
    }

    public MasterRateChoiceGachaWishModel[] get_MasterRateChoiceGachaWishesModels()
    {
        return Result();
    }

    public string get_MovieAssetbundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaModel.MemberSelectGachaType get_SelectGachaType()
    {
        return Result();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_SpinLimit()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public long get_StartAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public GachaTypeEnum get_Type()
    {
        return Result();
    }

    public int get_WishFixedSelectCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_WishLimitedSelectCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_WishSelectCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_MasterGacha(MasterGacha value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}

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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0
        // cmp w9, #0
        _ = MasterGacha.IsTicketOnlyGacha;
        // cmp w8, #0
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.TimestampToDateTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterGachaBonusItemReceivableRewardGroupsByGroupId(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return Result();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(UnityEngine.Debug.LogError);

    B15:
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
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B8:
        return Result();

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

    public string get_AssetbundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_DrawableGachaHour()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public long get_EndAt()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_ExistAnyGachaBonus()
    {
        return Result();
    }

    public bool get_ExistPrizeRewards()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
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
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterGachaBehavior[] get_GachaBehaviorsByGroupFilters()
    {
        return Result();
    }

    public int get_GachaBonusId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_GachaBonusItemReceivableRewardGroupId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterGachaBonusItemReceivableRewardGroup[] get_GachaBonusItemReceivableRewardGroups()
    {
        return Result();
    }

    public List<MasterGachaCardRarityRate> get_GachaCardRarityRates()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_GachaCeilItemId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<MasterGachaDetail> get_GachaDetails()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_GachaFreebieGroupId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterGachaInformation get_GachaInformation()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterGachaPickup[] get_GachaPickups()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_GachaType()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public DateTime get_GetEndAt()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsColorfulSelectGacha()
    {
        return Result();
    }

    public bool get_IsShowPeriod()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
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

    public string get_MovieAssetbundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_SpinLimit()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public long get_StartAt()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public GachaTypeEnum get_Type()
    {
        return Result();
    }

    public int get_WishFixedSelectCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_WishLimitedSelectCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_WishSelectCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_MasterGacha(MasterGacha value)
    {
        TailCall(Unresolved);
    }

}

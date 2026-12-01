// Sekai.ScreenLayerMysekaiDeliveryInformationModel
namespace Sekai;

class ScreenLayerMysekaiDeliveryInformationModel
{
    public ScreenLayerMysekaiDeliveryInformationModel(int[] birthdayPartyIds)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public MasterBirthdayParty GetCurrentMasterBirthdayParty()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public string GetTutorialSlideBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterRuleSlideByType(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B8;
        TailCall(System.String.Format);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void LoadFixtures()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterBirthdayPartyMysekaiFixturesByPartyId(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void LoadRewards()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterBirthdayPartyDeliveryTotalRewardsByPartyId(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void SetSelectedIndex(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B9;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        UnresolvedCall();

    B3:
        // cmp w20, #0
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B3;
    }

    public MasterBirthdayPartyDeliveryTotalReward[] get_CurrentMasterBirthdayPartyDeliveryTotalRewards()
    {
        return Result();
    }

    public MasterBirthdayParty[] get_CurrentMasterBirthdayPartyList()
    {
        return Result();
    }

    public MasterBirthdayPartyMysekaiFixture[] get_CurrentMasterBirthdayPartyMysekaiFixtures()
    {
        return Result();
    }

}

// Sekai.UserMysekaiFixtureGameCharacterPerformanceBonusModel
namespace Sekai;

class UserMysekaiFixtureGameCharacterPerformanceBonusModel
{
    public UserMysekaiFixtureGameCharacterPerformanceBonusModel(UserMysekaiFixtureGameCharacterPerformanceBonus userData)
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        // fcmp s1, s0

    B8:
        return Result();

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public float get_BonusRateFractionIncludeLimit()
    {
        return Result();
    }

    public bool get_Exist()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_GameCharacterId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}

// Sekai.UserMysekaiFixtureGameCharacterPerformanceBonusModel
namespace Sekai;

class UserMysekaiFixtureGameCharacterPerformanceBonusModel
{
    public UserMysekaiFixtureGameCharacterPerformanceBonusModel(UserMysekaiFixtureGameCharacterPerformanceBonus userData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CardUtility.GetFixtureBonusLimitRate(/* … */);
        TailCall(Sekai.UserMysekaiFixtureGameCharacterPerformanceBonusModel..ctor);
    }

    public UserMysekaiFixtureGameCharacterPerformanceBonusModel(UserMysekaiFixtureGameCharacterPerformanceBonus userData, float bonusRateLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        // fcmp s2, s0

    B6:
        return Result();

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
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

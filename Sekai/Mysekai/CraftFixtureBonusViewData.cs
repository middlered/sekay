// Sekai.Mysekai.CraftFixtureBonusViewData
namespace Sekai.Mysekai;

class CraftFixtureBonusViewData
{
    public CraftFixtureBonusViewData(int craftTargetId)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.Exist;
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x8 == 0) goto B34;
        if (w9 != 0) goto B15;
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B9:
        if (w8 == 0) goto B32;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B34;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CardUtility.GetFixtureBonusRateSum(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B20:
        if (w8 == 0) goto B28;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        UnresolvedCall();
    }

    public float get_BeforeFixtureRate()
    {
        return Result();
    }

    public bool get_Exist()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.get_Exist);

    B2:
        UnresolvedCall();
    }

    public int get_TargetCharacter2dId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_TargetGameCharacterId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel get__fixtureBonusModel()
    {
        return Result();
    }

}

// Sekai.MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel
namespace Sekai;

class MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel
{
    public MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel()
    {
        TailCall(System.Object..ctor);
    }

    public MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel(MasterMysekaiFixtureGameCharacterGroupPerformanceBonus master)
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
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        goto B15;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B9:
        if (w8 == 0) goto B20;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);

    B15:
        if (x8 == 0) goto B22;
        MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel.SetFixtureBonusTargetCharacterId(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B22:
        UnresolvedCall();
    }

    private void SetFixtureBonusTargetCharacterId()
    {
        // Generated implementations: 2, 212 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupsById(/* … */);
        if (x0 == 0) goto B30;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x21 != 0) goto B60;
        if (w10 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B53;
        // cmp w8, #2
        if (ArmCondition.LT) goto B22;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B16:
        if (w8 == 0) goto B51;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        CP.LogUtility.LogError(/* … */);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B53;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetAllMasterCharacter2D(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        goto B33;

    B30:
        if (x8 == 0) goto B53;
        UnresolvedCall();
        goto B36;

    B32:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B33:
        goto B44;

    B34:
        if (x8 == 0) goto B53;
        UnresolvedCall();

    B36:
        System.String.Format(/* … */);
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B38:
        if (w8 == 0) goto B47;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogError(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B53:
        UnresolvedCall();
    }

    public float get_BonusRatePercentage()
    {
        return Result();
    }

    public bool get_Exist()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public int get_MysekaiFixtureGameCharacterGroupId()
    {
        return Result();
    }

    public int get_TargetCharacter2dId()
    {
        return Result();
    }

    public int get_TargetGameCharacterId()
    {
        return Result();
    }

    private void set_TargetCharacter2dId(int value)
    {
        return;
    }

    private void set_TargetGameCharacterId(int value)
    {
        return;
    }

}

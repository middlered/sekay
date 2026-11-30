// Sekai.AreaExpUnitInformationSetter
namespace Sekai;

class AreaExpUnitInformationSetter
{
    public AreaExpUnitInformationSetter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void SetupCurrentStatus(UnitType unitType, UnitLogoLoader.Size logoSize = (UnitLogoLoader.Size)0)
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
        if (x0 == 0) goto B21;
        UnitLogoLoader.LoadForRuntime(/* … */);
        if (w20 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B21;
        UserDataManager.GetUnit(/* … */);
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B20;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        LevelUtility.GetLvMax(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        // cmp w9, w21
        // cmp w8, w10
        LevelUtility.GetNeedsLvUpExp(/* … */);
        if (x23 == 0) goto B21;
        UIPartsGaugeExp.Setup(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Text.fontSize;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B21;
        CallIndirect(x9);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void SetupStatus(UnitType unitType, int rank, int totalExp)
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x0 == 0) goto B29;
        UnitLogoLoader.LoadForRuntime(/* … */);
        if (w22 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B29;
        UserDataManager.GetUnit(/* … */);
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B28;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        LevelUtility.GetLvMax(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        // cmp w8, w22
        // cmp w19, w9
        LevelUtility.GetNeedsLvUpExp(/* … */);
        if (x23 == 0) goto B29;
        UIPartsGaugeExp.Setup(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterLevel(/* … */);
        if (w8 == 0) goto B19;
        if (x22 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x22 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.UI.Text.fontSize;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B29;
        CallIndirect(x9);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}

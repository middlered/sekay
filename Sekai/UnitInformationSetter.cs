// Sekai.UnitInformationSetter
namespace Sekai;

class UnitInformationSetter
{
    public UnitInformationSetter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void SetupCurrentStatus(UnitType unitType, UnitLogoLoader.Size size = (UnitLogoLoader.Size)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnitLogoLoader.LoadForRuntime(/* … */);
        if (w20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B8;
        UserDataManager.GetUnit(/* … */);
        if (x0 == 0) goto B7;
        UnitInformationSetter.SetupRankGauge(/* … */);
        UnitInformationSetter.SetupRankText(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupRankGauge(UserUnit userUnit)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        LevelUtility.GetLvMax(/* … */);
        if (x19 == 0) goto B9;
        LevelUtility.GetNeedsLvUpExp(/* … */);
        // cmp w9, w21
        // cmp w8, w10
        LevelUtility.GetNeedsLvUpExp(/* … */);
        if (x22 == 0) goto B9;
        TailCall(Sekai.UIPartsGaugeExp.Setup);

    B9:
        UnresolvedCall();
    }

    private void SetupRankText(UserUnit userUnit)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.UI.Text.fontSize;
        // fcmp s0, s1
        UnresolvedCall();
        if (x19 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

}

// Sekai.FacilityUtility
namespace Sekai;

class FacilityUtility
{
    private static bool CheckReleased(MasterReleaseCondition[] conditions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B11;
        if (x0 == 0) goto B11;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        if (x8 == 0) goto B10;
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool CheckReleased(string facilityType)
    {
        FacilityUtility.GetReleaseCondition(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.FacilityUtility.CheckReleased);

    B2:
        return Result();
    }

    public static void GenerateReleaseConditionsDialog(string facilityType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        FacilityUtility.GetReleaseConditionsText(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ReleaseConditionsDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private static MasterReleaseCondition[] GetReleaseCondition(string facilityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterFacilityByType(/* … */);
        if (x0 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B10:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        goto B19;

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        if (w8 == 0) goto B22;

    B19:
        UnresolvedCall();

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetReleaseConditionsText(string facilityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        FacilityUtility.GetReleaseCondition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (x19 == 0) goto B9;
        if (ArmCondition.LT) goto B14;
        goto B7;

    B22:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B13;

    B7:
        if (x9 == 0) goto B22;
        System.String.Concat(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        goto B22;

    B9:
        if (ArmCondition.LT) goto B16;

    B23:
        if (x9 != 0) goto B15;
        if (ArmCondition.NE) goto B23;

    B13:
        if (x19 == 0) goto B16;

    B14:
        TailJumpIndirect(x2);

    B15:
        System.String.Concat(/* … */);

    B16:
        UnresolvedCall();
    }

}

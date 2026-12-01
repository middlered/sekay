// Sekai.FreeGachaConfirmDialog
namespace Sekai;

class FreeGachaConfirmDialog
{
    public FreeGachaConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void SetBalloon()
    {
        // Generated implementations: 1, 308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaUtility.IsColorfulPassGacha(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B28;
        UIPartsBalloon.set_Enable(/* … */);
        UnresolvedCall();
        FreeGachaConfirmDialog.<SetBalloon>g__GetDisplayLimitText|9_0(/* … */);
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B7:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B28;
        TailCall(Sekai.UIPartsBalloon.set_MessageText);

    B12:
        if (x0 == 0) goto B28;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B28;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B16;
        GachaUtility.GetBeginnerGachaEndTime(/* … */);

    B16:
        if (x8 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B28;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B28;
        UIPartsBalloon.set_MessageText(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterGacha masterGacha, MasterGachaBehavior masterBehavor)
    {
        UnresolvedCall();
        UnresolvedCall();
        FreeGachaConfirmDialog.SetupRemainData(/* … */);
        FreeGachaConfirmDialog.SetupTextCaseFreeGacha(/* … */);
        TailCall(Sekai.FreeGachaConfirmDialog.SetBalloon);
    }

    private void SetupRemainData(MasterGachaBehavior masterBehavor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        GachaUtility.ShouldShowRemainSpinCountView(/* … */);
        if (w0 == 0) goto B11;
        GachaUtility.ExistExecuteLimit(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B17;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 == 0) goto B31;

    B7:
        if (x20 == 0) goto B31;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B13;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 != 0) goto B7;

    B31:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        // cmp w9, w8
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        return;

    B18:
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
        return;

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
    }

    private void SetupText()
    {
        TailCall(Sekai.FreeGachaConfirmDialog.SetupTextCaseFreeGacha);
    }

    private void SetupTextCaseFreeGacha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.String.Replace(/* … */);
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B7:
        if (w8 == 0) goto B10;
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

}

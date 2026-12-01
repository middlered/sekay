// Sekai.StampMissionEndAtNode
namespace Sekai;

class StampMissionEndAtNode
{
    public StampMissionEndAtNode()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void UpdateView(MasterPanelMissionCampaign currentPanelMissionMaster)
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
        if (x20 == 0) goto B30;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (x0 == 0) goto B30;
        // cmp w21, #0
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetDefaultFontEB(/* … */);
        // cmp w21, #0
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B14:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B23:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B26:
        // cmp w8, #4
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        if (x20 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetDefaultFontDB(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

}

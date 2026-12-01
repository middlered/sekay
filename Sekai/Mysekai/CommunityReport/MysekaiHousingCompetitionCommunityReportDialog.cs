// Sekai.Mysekai.CommunityReport.MysekaiHousingCompetitionCommunityReportDialog
namespace Sekai.Mysekai.CommunityReport;

class MysekaiHousingCompetitionCommunityReportDialog
{
    public MysekaiHousingCompetitionCommunityReportDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UserMysekaiHousingCompetitionReportPartType[] GetSelectedPartTypeArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private void OnCheckValueChanged(bool isOn)
    {
        TailCall(Sekai.Mysekai.CommunityReport.MysekaiHousingCompetitionCommunityReportDialog.Refresh);
    }

    protected override void OnClickOK()
    {
        if (x21 == 0) goto B2;
        Mysekai.CommunityReport.MysekaiHousingCompetitionCommunityReportDialog.GetSelectedPartTypeArray(/* … */);
        CallIndirect(x8);

    B2:
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    public void Refresh()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B10;

    B4:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public void Setup(Action<UserMysekaiHousingCompetitionReportPartType[]> onReported)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x22 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static UniTask<UserMysekaiHousingCompetitionReportPartType[]> ShowAsync(Action onCancel)
    {
        // Async MoveNext: 1528 bytes, 76 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.DialogBase.add_OnClose x1
        // Async call: Sekai.Mysekai.CommunityReport.MysekaiHousingCompetitionCommunityReportDialog.Refresh x1
        // Async call: Sekai.Mysekai.CommunityReport.MysekaiHousingCompetitionCommunityReportDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}

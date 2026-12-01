// Sekai.Mysekai.MysekaiHousingCompetitionConfirmResubmitDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionConfirmResubmitDialog
{
    public MysekaiHousingCompetitionConfirmResubmitDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiHousingCompetition.ConfirmResubmitViewData.Dispose(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.ConfirmResubmitViewData.Dispose);

    B5:
        UnresolvedCall();
    }

    private void Setup(ConfirmResubmitViewData viewData)
    {
        UnresolvedCall();
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.SubmitInfoView.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoView.Setup);

    B6:
        UnresolvedCall();
    }

    public static void Show(ConfirmResubmitViewData viewData, Action onResubmitCallback, Action onCancelCallback)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionConfirmResubmitDialog.Setup);

    B8:
        UnresolvedCall();
    }

}

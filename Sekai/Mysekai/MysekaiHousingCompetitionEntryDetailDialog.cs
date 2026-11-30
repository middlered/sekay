// Sekai.Mysekai.MysekaiHousingCompetitionEntryDetailDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionEntryDetailDialog
{
    public MysekaiHousingCompetitionEntryDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.Dispose);

    B2:
        UnresolvedCall();
    }

    private void OnSubmitIdCopyCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSubmitIdCopiedDialog.Show);

    B7:
        UnresolvedCall();
    }

    private void Setup(MysekaiHousingCompetitionEntryDetailDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.SubmissionThumbnailView.SetupAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B9:
        UnresolvedCall();
    }

    public static void Show(SubmitEntryData submitEntryData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionEntryDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

}

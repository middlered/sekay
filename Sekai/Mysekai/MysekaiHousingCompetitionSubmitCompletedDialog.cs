// Sekai.Mysekai.MysekaiHousingCompetitionSubmitCompletedDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitCompletedDialog
{
    public MysekaiHousingCompetitionSubmitCompletedDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose(/* … */);

    B3:
        TailCall(Sekai.SubWindowDialog.Close);

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnSubmitIdCopyCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSubmitIdCopiedDialog.Show);

    B9:
        UnresolvedCall();
    }

    private void Setup(MysekaiHousingCompetitionSubmitCompletedDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B8:
        UnresolvedCall();
    }

    public static void Show(MysekaiHousingCompetitionSubmitCompletedDialog.ViewData viewData)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionSubmitCompletedDialog.Setup);

    B8:
        UnresolvedCall();
    }

}

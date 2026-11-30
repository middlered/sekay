// Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionConfirmVisitSubmitDialog
{
    public MysekaiHousingCompetitionConfirmVisitSubmitDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B3:
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
    }

    private void Setup(MysekaiHousingCompetitionConfirmVisitSubmitDialog.ViewData viewData)
    {
        UnresolvedCall();
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B6:
        UnresolvedCall();
    }

    public static void Show(MysekaiHousingCompetitionConfirmVisitSubmitDialog.ViewData viewData, Action onVisitSubmitCallback)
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
        TailCall(Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog.Setup);

    B8:
        UnresolvedCall();
    }

}

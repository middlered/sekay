// Sekai.Mysekai.MysekaiHousingCompetitionSubmitIdCopiedDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitIdCopiedDialog
{
    public MysekaiHousingCompetitionSubmitIdCopiedDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void Setup(MysekaiHousingCompetitionSubmitIdCopiedDialog.ViewData viewData)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    public static void Show(MysekaiHousingCompetitionSubmitIdCopiedDialog.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B10;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B10:
        UnresolvedCall();
    }

}

// Sekai.Mysekai.MysekaiHousingCompetitionSubmissionDiscardDialog
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmissionDiscardDialog
{
    public MysekaiHousingCompetitionSubmissionDiscardDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void Setup(Texture2D screenShotTexture)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

    public static void Show(Texture2D screenShotTexture, Action onClickOk, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B9:
        UnresolvedCall();
    }

}

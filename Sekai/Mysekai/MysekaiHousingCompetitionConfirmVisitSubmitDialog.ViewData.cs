// Sekai.Mysekai.MysekaiHousingCompetitionConfirmVisitSubmitDialog.ViewData
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionConfirmVisitSubmitDialog.ViewData
{
    public ViewData(Texture2D submitScreenShotTexture, string submitTitle, string submitAuthor, string word)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Object.Destroy);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

}

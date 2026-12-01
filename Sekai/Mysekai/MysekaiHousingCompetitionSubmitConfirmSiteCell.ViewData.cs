// Sekai.Mysekai.MysekaiHousingCompetitionSubmitConfirmSiteCell.ViewData
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitConfirmSiteCell.ViewData
{
    public ViewData(Texture2D screenShotTexture, MysekaiSiteType siteType)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetitionSubmitConfirmSiteCell.ViewData.GetSiteName(/* … */);
        UnresolvedCall();
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private string GetSiteName(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w19, #1
        if (ArmCondition.GT) goto B18;
        if (w19 == 0) goto B6;
        // cmp w19, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B7;
        goto B11;

    B18:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w19, #3
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B7;
        goto B11;

    B6:
        if (w8 == 0) goto B11;

    B7:
        TailCall(Sekai.WordingManager.Get);

    B8:
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public Texture2D get_ScreenShotTexture()
    {
        return Result();
    }

    public string get_SiteName()
    {
        return Result();
    }

    private void set_ScreenShotTexture(Texture2D value)
    {
        TailCall(Unresolved);
    }

    private void set_SiteName(string value)
    {
        TailCall(Unresolved);
    }

}

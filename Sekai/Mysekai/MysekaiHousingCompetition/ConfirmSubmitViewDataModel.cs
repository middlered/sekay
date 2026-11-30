// Sekai.Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ConfirmSubmitViewDataModel
{
    public ConfirmSubmitViewDataModel(int mysekaiHousingCompetitionId, MysekaiHousingCompetitionSubmissionScope submissionScope, Texture2D screenShotTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B6;
        if (x1 != 0) goto B7;

    B6:

    B7:
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.ConfirmSubmitViewDataModel.GetSubmissionScopeTitle(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        return;
    }

    private string GetSubmissionScopeTitle(MysekaiHousingCompetitionSubmissionScope submissionScope)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B7;
        if (w19 != 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        if (w8 == 0) goto B21;
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 == 0) goto B22;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.WordingManager.Get);

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B14:
        if (w8 == 0) goto B29;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 != 0) goto B9;

    B22:
        if (w8 == 0) goto B31;
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 == 0) goto B32;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(Sekai.WordingManager.Get);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B31:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 != 0) goto B24;

    B32:
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B34:
        if (w8 == 0) goto B42;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        goto B20;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;
    }

    public bool IsAllowedToSubmit()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public void SetComment(string comment)
    {
        TailCall(Unresolved);
    }

    public void SetSubmitTitle(string submitTitle)
    {
        TailCall(Unresolved);
    }

    public string get_Comment()
    {
        return Result();
    }

    public bool get_HasSubmitTitle()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public string get_SubmitTitle()
    {
        return Result();
    }

    private void set_Comment(string value)
    {
        TailCall(Unresolved);
    }

    private void set_SubmitTitle(string value)
    {
        TailCall(Unresolved);
    }

}

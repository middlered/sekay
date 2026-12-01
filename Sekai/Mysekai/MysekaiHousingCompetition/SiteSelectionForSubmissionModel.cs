// Sekai.Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SiteSelectionForSubmissionModel
{
    public SiteSelectionForSubmissionModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.GetRestrictSubmissionScopeTitle(/* … */);
        TailCall(Unresolved);
    }

    private MysekaiSiteType ConvertToSiteType(SiteSelectionForSubmissionModel.DisplaySiteType displaySiteType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w19, #4
        if (ArmCondition.HS) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #4
        if (ArmCondition.LO) goto B2;

    B4:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    private MysekaiHousingCompetitionSubmissionScope ConvertToSubmissionScope(SiteSelectionForSubmissionModel.DisplaySubmissionScope displaySubmissionScope)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        // cmp w19, #2
        if (ArmCondition.HS) goto B4;

    B19:
        return Result();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #2
        if (ArmCondition.LO) goto B19;

    B4:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B6:
        if (w8 == 0) goto B24;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B24:
        UnresolvedCall();
        goto B21;
    }

    public SiteSelectionForSubmissionResult CreateFailureResult()
    {
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSubmissionScope(/* … */);
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        return Result();
    }

    public SiteSelectionForSubmissionResult CreateSuccessResult()
    {
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSubmissionScope(/* … */);
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        return Result();
    }

    private SiteSelectionForSubmissionModel.DisplaySiteType GetAdjustedDisplaySiteType(SiteSelectionForSubmissionModel.DisplaySiteType value)
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B3:
        return Result();
    }

    private string GetRestrictSubmissionScopeTitle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B17;

    B15:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.WordingManager.Get);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B17:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (w8 == 0) goto B13;
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 == 0) goto B14;

    B18:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.WordingManager.Get);

    B13:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 != 0) goto B18;

    B14:
        return Result();
    }

    private MysekaiSiteType GetSelectedSiteType()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType);
    }

    private MysekaiHousingCompetitionSubmissionScope GetSelectedSubmissionScope()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSubmissionScope);
    }

    public bool IsSelectableSiteType(int displayIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        if (w9 == 0) goto B12;

    B10:
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B11:
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        if (w9 != 0) goto B10;

    B12:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsReleasedSiteType(/* … */);
        if (w0 == 0) goto B3;

    B6:
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        // cmp w0, #2
        if (ArmCondition.LO) goto B8;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSubmissionScope(/* … */);
        // cmp w0, #0
        return Result();

    B8:
        return Result();
    }

    public bool IsValidSiteType(int displayIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        if (w9 == 0) goto B9;

    B7:
        TailCall(Sekai.Mysekai.MysekaiUtility.IsReleasedSiteType);

    B8:
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionModel.ConvertToSiteType(/* … */);
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.IsReleasedSiteType);
    }

    private void RefreshDisplaySiteType(SiteSelectionForSubmissionModel.DisplaySiteType value)
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B3:
        return;
    }

    public void RefreshDisplaySiteType(int index)
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B3:
        return;
    }

    public void RefreshDisplaySubmissionScope(int index)
    {
        // cmp w9, #2
        // ccmp w1, #1, #0, eq
        return;
    }

    public int get_SelectedSiteTypeIndex()
    {
        return Result();
    }

    public int get_SelectedSubmissionScopeIndex()
    {
        return Result();
    }

}

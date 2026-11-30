// Sekai.Mysekai.MysekaiHousingCompetition.SiteSelectionForSubmissionResult
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SiteSelectionForSubmissionResult
{
    public SiteSelectionForSubmissionResult(MysekaiHousingCompetitionSubmissionScope submissionScope, MysekaiSiteType siteType, bool isSuccess)
    {
        return Result();
    }

    public static SiteSelectionForSubmissionResult CreateEmpty()
    {
        return Result();
    }

}

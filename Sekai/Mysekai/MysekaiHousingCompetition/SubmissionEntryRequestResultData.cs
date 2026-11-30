// Sekai.Mysekai.MysekaiHousingCompetition.SubmissionEntryRequestResultData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmissionEntryRequestResultData
{
    public SubmissionEntryRequestResultData(SubmissionEntryRequestResultType result, UserMysekaiHousingCompetitionEntryResponse response)
    {
        TailCall(Unresolved);
    }

    public bool get_IsSuccess()
    {
        // cmp w8, #1
        return Result();
    }

}

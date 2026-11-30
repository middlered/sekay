// Sekai.Mysekai.MysekaiHousingCompetitionSubmitCompletedDialog.ViewData
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitCompletedDialog.ViewData
{
    public ViewData(SubmitInfoData submitInfoData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose);

    B2:
        UnresolvedCall();
    }

    public string get_SubmitId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}

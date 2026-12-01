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
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitInfoData.Dispose);

    B5:
        UnresolvedCall();
    }

    public string get_SubmitId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}

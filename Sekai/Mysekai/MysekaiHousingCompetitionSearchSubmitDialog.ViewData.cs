// Sekai.Mysekai.MysekaiHousingCompetitionSearchSubmitDialog.ViewData
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSearchSubmitDialog.ViewData
{
    public ViewData(Action<string> onSearchSubmitCallback)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public void InvokeOnSearchSubmitCallback(string submitId)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private Action<string> get_OnSearchSubmitCallback()
    {
        return Result();
    }

    private void set_OnSearchSubmitCallback(Action<string> value)
    {
        TailCall(Unresolved);
    }

}

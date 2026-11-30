// Sekai.AreaExpUnitCell.ViewData
namespace Sekai;

class AreaExpUnitCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public List<MasterGameCharacter> get_Characters()
    {
        return Result();
    }

    public UnitUpdateExpResult get_UnitExpResult()
    {
        return Result();
    }

    public void set_Characters(List<MasterGameCharacter> value)
    {
        TailCall(Unresolved);
    }

    public void set_UnitExpResult(UnitUpdateExpResult value)
    {
        TailCall(Unresolved);
    }

}

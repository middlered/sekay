// Sekai.Mysekai.MysekaiConvertRandomBlueprintSelectCellData
namespace Sekai.Mysekai;

class MysekaiConvertRandomBlueprintSelectCellData
{
    public MysekaiConvertRandomBlueprintSelectCellData(MasterMysekaiConvertItemObtainMysekaiBlueprintChoice masterMysekaiConvertItemObtainMysekaiBlueprintChoice, Action<int> onSelected)
    {
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B2;
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void SetSelected(bool isSelected)
    {
        return;
    }

    public int get_ChoiceId()
    {
        return Result();
    }

    public int get_FixtureCountInGroup()
    {
        return Result();
    }

    public string get_FixtureGroupName()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

}

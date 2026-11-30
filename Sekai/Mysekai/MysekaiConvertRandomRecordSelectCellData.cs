// Sekai.Mysekai.MysekaiConvertRandomRecordSelectCellData
namespace Sekai.Mysekai;

class MysekaiConvertRandomRecordSelectCellData
{
    public MysekaiConvertRandomRecordSelectCellData(MasterMysekaiMusicRecordCategory masterMysekaiMusicRecordCategory, Action<int> onSelected)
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
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SetSelected(bool isSelected)
    {
        return;
    }

    public int get_CategoryId()
    {
        return Result();
    }

    public string get_CategoryName()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public int get_RecordCountInCategory()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_IsSelected(bool value)
    {
        return;
    }

}

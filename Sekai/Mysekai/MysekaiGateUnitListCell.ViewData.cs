// Sekai.Mysekai.MysekaiGateUnitListCell.ViewData
namespace Sekai.Mysekai;

class MysekaiGateUnitListCell.ViewData
{
    public ViewData(int gateId, UnitType unitType, bool isSettingArea, bool isSelected, bool canSelect, Action<int> onSelected, string thumbnailAssetBundleName, string thumbnailFileName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public bool get_CanSelect()
    {
        return Result();
    }

    public int get_GateId()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsSettingArea()
    {
        return Result();
    }

    public Action<int> get_OnSelected()
    {
        return Result();
    }

    public string get_ThumbnailAssetBundleName()
    {
        return Result();
    }

    public string get_ThumbnailFileName()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

}

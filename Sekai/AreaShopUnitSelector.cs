// Sekai.AreaShopUnitSelector
namespace Sekai;

class AreaShopUnitSelector
{
    public AreaShopUnitSelector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsTabGroup.Setup);

    B2:
        UnresolvedCall();
    }

    public void Setup(int type)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsTabGroup.Setup);

    B2:
        UnresolvedCall();
    }

    public int get_CurrentSelectedIndex()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Action<int> get_OnSelectCell()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_OnSelectCell(Action<int> value)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

}

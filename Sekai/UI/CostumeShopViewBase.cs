// Sekai.UI.CostumeShopViewBase
namespace Sekai.UI;

class CostumeShopViewBase
{
    protected CostumeShopViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void OnInit(MasterGameCharacter masterCharacter, UnitType selectUnitType, CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrderBy, ScreenLayerCostumeShop.FilterType filterType, Action<int> onFinishCreateViewList)
    {
        UnresolvedCall();
        return;
    }

}

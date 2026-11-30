// Sekai.EventRanking.EventRankingContent.TabCellData
namespace Sekai.EventRanking;

class EventRankingContent.TabCellData
{
    public TabCellData(EventRankingContent.PageType pageType, string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        TailCall(Unresolved);
    }

    public EventRankingContent.PageType get_PageType()
    {
        return Result();
    }

    public UIPartsLeftTabListTextCell.TextViewData get_TextViewData()
    {
        return Result();
    }

}

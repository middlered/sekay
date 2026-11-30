// Sekai.Mysekai.ContentList.ContentListSelectorCell.ContentListSelectorCellViewData
namespace Sekai.Mysekai.ContentList;

class ContentListSelectorCell.ContentListSelectorCellViewData
{
    public ContentListSelectorCellViewData(int index, ContentListSelectorCellSettingData settingData)
    {
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        TailCall(Unresolved);
    }

    public Sprite get_DisableSprite()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Color get_SelectColor()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Sprite get_Sprite()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Color get_UnselectColor()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}

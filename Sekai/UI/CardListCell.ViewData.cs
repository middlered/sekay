// Sekai.UI.CardListCell.ViewData
namespace Sekai.UI;

class CardListCell.ViewData
{
    public ViewData(CardThumbnailViewDataBase data, CardListCell.ViewData.EditType type, bool isSelect)
    {
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        return Result();
    }

    public ViewData(UserCard userCard, CardListCell.ViewData.EditType type, bool isSelect)
    {
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        return Result();
    }

    public bool get_IsSelect()
    {
        return Result();
    }

    public CardListCell.ViewData.EditType get_Type()
    {
        return Result();
    }

    public void set_IsSelect(bool value)
    {
        return;
    }

    public void set_Type(CardListCell.ViewData.EditType value)
    {
        return;
    }

}

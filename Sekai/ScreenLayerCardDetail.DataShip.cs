// Sekai.ScreenLayerCardDetail.DataShip
namespace Sekai;

class ScreenLayerCardDetail.DataShip
{
    public DataShip(CardViewDataBase cardViewData)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (x19 == 0) goto B2;
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

    public DataShip(int cardId, UserCard userCard, bool allowGrowth)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_AllowGrowth()
    {
        return Result();
    }

    public int get_CardId()
    {
        return Result();
    }

    public UserCard get_UserCard()
    {
        return Result();
    }

    public void set_AllowGrowth(bool value)
    {
        return;
    }

    public void set_CardId(int value)
    {
        return;
    }

    public void set_UserCard(UserCard value)
    {
        TailCall(Unresolved);
    }

}

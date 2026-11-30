// Sekai.DataShipBase
namespace Sekai;

class DataShipBase
{
    protected DataShipBase(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetTotalPower(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_AfterTotalParam()
    {
        return Result();
    }

    public int get_BeforeTotalParam()
    {
        return Result();
    }

    public int get_CardId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public CardDeckCutOutViewDataBase get_CardViewData()
    {
        return Result();
    }

    public MasterCard get_MasterCard()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterGameCharacter get_MasterCharacter()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public UserCard get_UserCard()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    protected void set_BeforeTotalParam(int value)
    {
        return;
    }

}

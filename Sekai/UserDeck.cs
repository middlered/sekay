// Sekai.UserDeck
namespace Sekai;

class UserDeck
{
    public UserDeck()
    {
        TailCall(System.Object..ctor);
    }

    public UserDeck(long userId, int deckId, string deckName, int[] cardIds)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LE) goto B9;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #3
        if (ArmCondition.LS) goto B13;
        // cmp w8, #4
        if (ArmCondition.NE) goto B14;
        return Result();

    B8:
        goto B11;

    B9:
        if (w8 == 0) goto B16;

    B11:

    B12:

    B13:
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

}

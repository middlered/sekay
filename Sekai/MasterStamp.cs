// Sekai.MasterStamp
namespace Sekai;

class MasterStamp
{
    public MasterStamp()
    {
        TailCall(System.Object..ctor);
    }

    public int[] get_CharacterIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #2
        if (ArmCondition.LS) goto B9;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #4
        if (ArmCondition.LS) goto B9;
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

}

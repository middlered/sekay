// Sekai.AnotherCutIn.AnotherCutInCollectResult
namespace Sekai.AnotherCutIn;

class AnotherCutInCollectResult
{
    public AnotherCutInCollectResult(bool[] isSlotUnlock)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public bool IsUnlockCutIn(int cutInOrder)
    {
        if ((w1 & (1UL << 31)) != 0) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w1
        if (ArmCondition.LE) goto B8;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool[] get_IsUnlock()
    {
        return Result();
    }

}

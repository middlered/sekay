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
        if ((w1 & (1UL << 31)) != 0) goto B4;
        if (x8 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LE) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool[] get_IsUnlock()
    {
        return Result();
    }

}

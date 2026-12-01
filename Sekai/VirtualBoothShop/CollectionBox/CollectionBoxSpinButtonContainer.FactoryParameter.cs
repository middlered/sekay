// Sekai.VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.FactoryParameter
namespace Sekai.VirtualBoothShop.CollectionBox;

class CollectionBoxSpinButtonContainer.FactoryParameter
{
    public FactoryParameter(int behaviourId, int spinCount, CollectionGachaPageView.ICollectionGachaPageViewHandler handler)
    {
        TailCall(Unresolved);
    }

    public bool Equals(CollectionBoxSpinButtonContainer.FactoryParameter other)
    {
        // cmp w8, w1
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B7;

    B4:
        return Result();

    B7:
        // cmp x8, x9
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        // cmp w9, w8
        return Result();

    B9:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        return Result();
    }

}

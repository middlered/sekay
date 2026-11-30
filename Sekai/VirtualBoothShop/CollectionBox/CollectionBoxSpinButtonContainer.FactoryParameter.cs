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
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        // cmp w9, w8
        return Result();
    }

    public override int GetHashCode()
    {
        return Result();
    }

}

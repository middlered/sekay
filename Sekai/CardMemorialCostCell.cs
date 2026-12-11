// Sekai.CardMemorialCostCell
namespace Sekai;

class CardMemorialCostCell
{
    public CardMemorialCostCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CardDetailMemorialViewData.CostInfo costInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserResourcePriceCell.Setup);

    B5:
        UnresolvedCall();
    }

}

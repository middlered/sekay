// Sekai.VirtualLiveShopExchangeConfirmCell
namespace Sekai;

class VirtualLiveShopExchangeConfirmCell
{
    public VirtualLiveShopExchangeConfirmCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(VirtualLiveShopExchangeConfirmCell.CostType costType, int costNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B7;
        if (w21 != 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B22;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = ChargedCurrency.Total;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B21;
        CallIndirect(x9);
        goto B22;

    B16:

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B21;
        TailCall(Sekai.UIPartsShopExchangeConfirmCell.SetUp);

    B21:
        UnresolvedCall();
    }

    public VirtualLiveShopExchangeConfirmCell.CostType get_CurrentCostType()
    {
        return Result();
    }

    public bool get_IsEnough()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_CurrentCostType(VirtualLiveShopExchangeConfirmCell.CostType value)
    {
        return;
    }

}

// Sekai.ExchangeShopCellMultipleMeansCostView
namespace Sekai;

class ExchangeShopCellMultipleMeansCostView
{
    public ExchangeShopCellMultipleMeansCostView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(ExchangeShopCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x19 == 0) goto B21;
        if (x8 == 0) goto B26;
        // cmp w9, #2
        if (ArmCondition.LO) goto B27;
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.ExchangeShopCellMultipleMeansCostView.SetupMultipleMeansCost);

    B26:
        TailCall(Sekai.ExchangeShopCellMultipleMeansCostView.SetupSingleMeansCost);

    B27:
        TailCall(Sekai.ExchangeShopCellMultipleMeansCostView.SetupSingleMeansCost);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    private void SetupMultipleMeansCost(ExchangeShopCell.CostViewData[] costs)
    {
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B15;
        if (w8 == 0) goto B16;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        ExchangeShopExchangeCostParts.Setup(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        ExchangeShopExchangeCostParts.Setup(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void SetupSingleMeansCost(ExchangeShopCell.CostViewData[] costs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.GE) goto B35;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B50;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        TailCall(Sekai.ExchangeShopExchangeCostParts.Setup);

    B15:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B17:
        if (w8 == 0) goto B31;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B24:
        if (w8 == 0) goto B34;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        System.String.Format(/* … */);
        if (x19 == 0) goto B49;
        TailJumpIndirect(x3);

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B31:
        UnresolvedCall();
        goto B18;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B34:
        UnresolvedCall();
        goto B25;

    B35:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B49;
        goto B39;

    B38:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B49;

    B39:
        // cmp x9, x10
        if (ArmCondition.GE) goto B59;
        // cmp x9, x8
        if (ArmCondition.GE) goto B57;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        ExchangeShopExchangeCostParts.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        goto B38;

    B57:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        goto B38;

    B59:
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}

// Sekai.RateChoiceGachaRegisterConfirmMultipleLineDialog
namespace Sekai;

class RateChoiceGachaRegisterConfirmMultipleLineDialog
{
    public RateChoiceGachaRegisterConfirmMultipleLineDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void DisposeLists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        // cmp w20, #1
        if (ArmCondition.MI) goto B16;
        goto B7;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        // cmp w20, #0
        if (ArmCondition.LE) goto B15;

    B7:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x21 == 0) goto B21;
        RateChoiceGachaRegisterConfirmCardList.Dispose(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:
        if (x21 == 0) goto B21;

    B16:
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B19;
        System.Array.Clear(/* … */);

    B19:
        return;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnClosed()
    {
        TailCall(Sekai.RateChoiceGachaRegisterConfirmMultipleLineDialog.DisposeLists);
    }

    public void Setup(RateChoiceWishModel[] rateChoiceWishes, Action onClickOk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x25 == 0) goto B12;
        if (x0 == 0) goto B12;
        RateChoiceGachaRegisterConfirmCardList.Setup(/* … */);
        RateChoiceGachaRegisterConfirmCardList.UpdateSelectedCards(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}

// Sekai.SupportDeckEditCardSelectView
namespace Sekai;

class SupportDeckEditCardSelectView
{
    public SupportDeckEditCardSelectView()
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

    public void Setup(MasterEvent masterEvent, SupportDeckData supportDeckData, CardDeckCutOutViewDataBase currentData, CardDeckCutOutViewDataBase changedData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B54:
        if (x23 == 0) goto B38;
        SupportDeckData.GetSupportDeckBonus(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 == 0) goto B57;
        goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<SupportDeckBonusView.ViewData>(/* … */);
        if (x0 == 0) goto B38;
        SupportDeckBonusView.Setup(/* … */);
        if (x24 == 0) goto B38;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<SupportDeckData>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x19 == 0) goto B38;
        SupportDeckData.SetMember(/* … */);
        SupportDeckData.GetSupportDeckBonus(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B11:
        if (w8 == 0) goto B31;

    B41:
        System.Decimal.Truncate(/* … */);
        if (w9 == 0) goto B53;
        System.Decimal.op_Explicit(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B15:
        if (w8 == 0) goto B37;

    B62:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        ColorUtility.GetChangedValueTextColor(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        ColorUtility.GetChangedValueTextColor(/* … */);
        UnresolvedCall();
        CallConstructor<SupportDeckBonusView.ViewData>(/* … */);
        if (x0 == 0) goto B38;
        goto B27;

    B24:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<SupportDeckBonusView.ViewData>(/* … */);
        if (x0 == 0) goto B38;

    B27:
        SupportDeckBonusView.Setup(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B67;
        return;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B31:
        UnresolvedCall();
        goto B41;

    B53:
        UnresolvedCall();
        System.Decimal.op_Explicit(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B37:
        UnresolvedCall();
        goto B62;

    B38:
        UnresolvedCall();

    B67:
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

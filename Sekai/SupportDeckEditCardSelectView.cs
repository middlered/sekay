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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x27 == 0) goto B23;
        SupportDeckData.GetSupportDeckBonus(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        SupportDeckBonusView.Setup(/* … */);
        if (x23 == 0) goto B23;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<SupportDeckData>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x19 == 0) goto B23;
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

    B16:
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
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        ColorUtility.GetChangedValueTextColor(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B27;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B27:
        SupportDeckBonusView.Setup(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B38;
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
        if (w8 != 0) goto B16;

    B37:
        UnresolvedCall();
        goto B16;

    B38:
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

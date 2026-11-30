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
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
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
        if (w8 == 0) goto B29;
        if (w8 == 0) goto B30;

    B11:
        if (w8 == 0) goto B31;

    B12:
        System.Decimal.Truncate(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Decimal.op_Explicit(/* … */);
        if (w8 == 0) goto B32;
        if (w8 == 0) goto B33;

    B16:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        ColorUtility.GetChangedValueTextColor(/* … */);
        if (w8 == 0) goto B34;
        if (w8 == 0) goto B35;

    B20:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        if (w8 == 0) goto B36;
        if (w8 == 0) goto B37;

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
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B27:
        SupportDeckBonusView.Setup(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B38;
        return;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B31:
        UnresolvedCall();
        goto B12;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B33:
        UnresolvedCall();
        goto B16;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B35:
        UnresolvedCall();
        goto B20;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B37:
        UnresolvedCall();
        goto B22;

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

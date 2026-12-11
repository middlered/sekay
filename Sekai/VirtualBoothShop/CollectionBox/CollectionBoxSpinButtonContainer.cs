// Sekai.VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer
namespace Sekai.VirtualBoothShop.CollectionBox;

class CollectionBoxSpinButtonContainer
{
    public CollectionBoxSpinButtonContainer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DestroyAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        goto B11;

    B10:
        UnityEngine.Object.Destroy(/* … */);

    B11:
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B29:
        if (x21 == 0) goto B37;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x20 != 0) goto B49;
        if (x19 == 0) goto B48;
        UnresolvedCall();
        if (w0 == 0) goto B42;
        // cmp w2, #1
        if (ArmCondition.LT) goto B43;
        System.Array.Clear(/* … */);
        goto B43;

    B42:

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B30;
        goto B37;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InstantiateSpinButton(int count)
    {
        VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.DestroyAll(/* … */);
        TailCall(Sekai.VirtualBoothShop.CollectionBox.CollectionBoxSpinButtonContainer.InstantiateSpinButtonCore);
    }

    private void InstantiateSpinButtonCore(int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.LT) goto B24;

    B4:
        if (w8 == 0) goto B13;
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (w23 == 0) goto B14;

    B6:
        if (x22 == 0) goto B25;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B30;
        goto B25;

    B13:
        UnresolvedCall();
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (w23 != 0) goto B6;

    B14:
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B25;
        goto B33;

    B18:
        CallIndirect(x8);
        if (x21 == 0) goto B25;

    B30:
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B25;

    B33:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        // cmp w23, w19
        if (ArmCondition.NE) goto B4;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public IReadOnlyList<CollectionGachaSpinButton> get_SpinButtons()
    {
        return Result();
    }

}

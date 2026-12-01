// Sekai.UI.Dialog.CollectionGachaDetailDialog
namespace Sekai.UI.Dialog;

class CollectionGachaDetailDialog
{
    public CollectionGachaDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void ChangePage(int pageIndex)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        // cmp w21, w20
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    private void OnToggleTabSelected(int index)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp x20, x9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        // cmp x21, x20
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Setup(int gachaId, List<UserResource> userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B35;
        UnresolvedCall();
        if (x23 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B47;

    B6:
        UnresolvedCall();

    B7:
        CallIndirect(x8);

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B17;

    B47:
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B8;
        if (x9 == 0) goto B6;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;
        goto B6;

    B16:
        goto B7;

    B17:
        if (x20 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B37;
        VirtualBoothShop.Dialog.CollectionGachaContentCell.Setup(/* … */);
        goto B19;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x8 == 0) goto B35;

    B32:
        // cmp x20, x9
        if (ArmCondition.GE) goto B36;
        if (x0 == 0) goto B35;
        // cmp x20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B32;

    B35:
        UnresolvedCall();

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}

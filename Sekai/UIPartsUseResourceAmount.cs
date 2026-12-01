// Sekai.UIPartsUseResourceAmount
namespace Sekai;

class UIPartsUseResourceAmount
{
    public UIPartsUseResourceAmount()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int costAmount, int possessionAmount, ResourceType resourceType, int resourceId, Nullable<int> paidPossession)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UI.ResourceIconLoader.Load(/* … */);
        if (x0 == 0) goto B40;
        UI.ResourceIconLoader.Load(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B40;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B40;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        // cmp w20, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        // cmp w20, #7
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B44:
        if (w9 == 0) goto B48;

    B45:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B21;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B14:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w20, #7
        UnityEngine.RectOffset.set_left(/* … */);
        if (w9 != 0) goto B45;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B18:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w20, #7
        UnityEngine.RectOffset.set_left(/* … */);

    B21:
        if (x0 == 0) goto B40;
        // cmp w20, #6
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B51;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        goto B52;

    B51:

    B52:
        if (x20 == 0) goto B40;
        CallIndirect(x9);
        // cmp w8, w9
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x20 == 0) goto B40;
        CallIndirect(x9);
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x19 == 0) goto B40;
        CallIndirect(x9);
        return;

    B40:
        UnresolvedCall();
    }

}

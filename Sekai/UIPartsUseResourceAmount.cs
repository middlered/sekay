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
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B10:
        if (w8 == 0) goto B17;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B21;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B14:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        // cmp w20, #7
        UnityEngine.RectOffset.set_left(/* … */);
        if (w8 != 0) goto B11;

    B17:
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
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (w8 == 0) goto B27;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x20 != 0) goto B28;
        goto B40;

    B27:
        if (x20 == 0) goto B40;

    B28:
        CallIndirect(x9);
        // cmp w9, w10
        if (ArmCondition.GE) goto B32;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        goto B35;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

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

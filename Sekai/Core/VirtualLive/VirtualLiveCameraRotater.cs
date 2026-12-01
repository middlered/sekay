// Sekai.Core.VirtualLive.VirtualLiveCameraRotater
namespace Sekai.Core.VirtualLive;

class VirtualLiveCameraRotater
{
    public VirtualLiveCameraRotater(VirtualLiveController controller)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void EndDrag(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x20 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w20, w22
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x20 == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w21, w23
        if (ArmCondition.NE) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B27;
        _ = UnityEngine.Screen.dpi;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x19 == 0) goto B27;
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

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void StartDrag(PointerEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B8;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        return;

    B8:
        UnresolvedCall();
    }

}

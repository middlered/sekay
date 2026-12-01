// Sekai.ScreenLayerAssetRemoving
namespace Sekai;

class ScreenLayerAssetRemoving
{
    public ScreenLayerAssetRemoving()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;
    }

    public void Hold(Object holdObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B7:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void Release(Object holdObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #0
        if (ArmCondition.GT) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void ResetGauge()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(int removeAssetNum)
    {
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B3;
        if (x0 == 0) goto B4;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateGaugeProgress(int removeNum)
    {
        // fcmp s0, s8
        if (ArmCondition.HI) goto B3;
        if (x8 == 0) goto B4;
        CallIndirect(x10);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}

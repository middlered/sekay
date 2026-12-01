// Sekai.Core.Live.Component.CutInController
namespace Sekai.Core.Live.Component;

class CutInController
{
    public CutInController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public void BeginCutIn(CutInClip clip, double time)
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

    B2:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B62;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B62;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B42;
        if (x19 == 0) goto B62;
        Core.Live.Component.CutInController.OnSuppressSpringBoneUpdate(/* … */);
        if (x21 == 0) goto B62;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B18;
        goto B62;

    B17:
        CallIndirect(x8);
        if (x21 == 0) goto B62;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B25;
        goto B62;

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B62;

    B25:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B33;
        UnresolvedCall();
        if (x21 == 0) goto B62;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B48;
        goto B62;

    B33:
        if (x0 == 0) goto B62;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B36:
        if (w8 == 0) goto B45;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);

    B42:
        return;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B47:
        CallIndirect(x8);
        if (x21 == 0) goto B62;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B62;
        // cmp w9, w10
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B62;
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    public void ClearTransitionColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B9;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public void EndCutIn(double time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B59;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B59;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B58;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B19;
        goto B59;

    B18:
        CallIndirect(x8);
        if (x20 == 0) goto B59;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B26;
        goto B59;

    B25:
        CallIndirect(x8);
        if (x20 == 0) goto B59;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B33;
        goto B59;

    B32:
        CallIndirect(x8);
        if (x8 == 0) goto B59;

    B33:
        if (x0 == 0) goto B59;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B50;
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B43;
        goto B59;

    B42:
        CallIndirect(x8);
        if (x20 == 0) goto B59;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        if (w8 == 0) goto B54;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B55;
        goto B57;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B57;

    B55:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;

    B57:
        UnresolvedCall();

    B58:
        return;

    B59:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public void OnSuppressSpringBoneUpdate(CutInController.PlayerType playerType, bool offscreenSimulate, int id = -1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B5;
        if (w22 != 0) goto B23;
        goto B7;

    B5:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B7:
        if (x19 == 0) goto B22;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (w20 != 0) goto B15;

    B13:
        return;

    B14:
        CallIndirect(x8);
        if (w20 == 0) goto B13;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnUpdateCutIn(double globalTime, CutInClip clip)
    {
        if (x1 == 0) goto B17;
        // fcmp d0, d4
        if (ArmCondition.LT) goto B5;
        // fcmp d0, #0.0
        if (ArmCondition.PL) goto B5;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 != 0) goto B15;
        goto B17;

    B5:
        // fcmp d0, #0.0
        if (ArmCondition.MI) goto B10;
        // fcmp d3, d0
        if (ArmCondition.GT) goto B12;
        // fcmp d1, d0
        if (ArmCondition.GT) goto B14;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 != 0) goto B15;
        goto B17;

    B10:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 != 0) goto B15;
        goto B17;

    B12:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 != 0) goto B15;
        goto B17;

    B14:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B17;

    B15:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B17;
        return;

    B17:
        UnresolvedCall();
    }

    public void RegisterCutinTimeline(int cutInOrder, IMusicVideo3DPlayer player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void RegisterMainTimeline(IMusicVideo3DPlayer player)
    {
        TailCall(Unresolved);
    }

    private double Remap(double x, double a, double b, double c, double d)
    {
        return Result();
    }

    public void SetIsUseSubCameraArray(bool[] isUseArray)
    {
        TailCall(Unresolved);
    }

    private void SetTransition(Color color, float alpha)
    {
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B3;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public static CutInController get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private bool get_IsRegisteredTimeline()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private CutInTransition get_Transition()
    {
        TailCall(Sekai.Scripts.Live.CutIn.CutInTransition.get_Instance);
    }

    private static void set_Instance(CutInController value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}

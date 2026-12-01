// Sekai.Rendering.ProFlare
namespace Sekai.Rendering;

class ProFlare
{
    public ProFlare()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B10;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        UnresolvedCall();
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B10;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void Awake()
    {
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        TailCall(Unresolved);
    }

    private void Init()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x0 == 0) goto B27;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 != 0) goto B12;

    B27:
        UnresolvedCall();

    B28:
        if (w8 == 0) goto B31;
        if (w9 == 0) goto B32;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B26;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B30;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B27;
        Rendering.ProFlareBatch.AddFlare(/* … */);

    B26:
        return;
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        if (w8 == 0) goto B12;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B48;
        Rendering.ProFlareBatch.RemoveFlare(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        goto B45;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B50:
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B22;
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B19:
        if (w8 == 0) goto B32;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;
        goto B45;

    B22:
        if (w9 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B24:
        if (w8 == 0) goto B41;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;
        goto B45;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B28:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Object.Destroy(/* … */);
        if (w8 != 0) goto B20;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B33:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B61;
        TailCall(UnityEngine.Object.Destroy);

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B37:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (w8 != 0) goto B25;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B42:
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B62;
        TailCall(UnityEngine.Object.DestroyImmediate);

    B45:
        return;

    B61:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B62:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);

    B48:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        Rendering.ProFlareBatch.RemoveFlare(/* … */);
        if (x8 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    private void OnDrawGizmos()
    {
        UnityEngine.Gizmos.set_color(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        TailCall(UnityEngine.Gizmos.DrawSphere);

    B2:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.Rendering.ProFlare.Init);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B16;
        TailCall(Sekai.Rendering.ProFlare.Init);

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B15:
        TailCall(Sekai.Rendering.ProFlare.Init);

    B16:
        UnresolvedCall();
    }

    public void ReInitialise()
    {
        TailCall(Sekai.Rendering.ProFlare.Init);
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B25;
        goto B12;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        Rendering.ProFlare.Init(/* … */);
        if (x0 == 0) goto B12;

    B25:

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B12:
        UnresolvedCall();

    B26:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B21;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B21:
        Rendering.ProFlare.setupSunMode(/* … */);

    B22:
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Rendering.ProFlare.Init);
    }

    public void setupSunMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x22 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_parent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localPosition);

    B9:
        UnresolvedCall();
    }

}

// Sekai.Rendering.LensFlareSettings
namespace Sekai.Rendering;

class LensFlareSettings
{
    public LensFlareSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.forward;
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B8;

    B6:
        return;

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void CreateRenderingData(List<FlareInputData> inputDataList, List<FlareElementData> elementDataList, Camera targetCamera, Vector3 cameraPosition, Vector3 cameraForward, int elementMaxNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if (x19 == 0) goto B22;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B22;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B8:
        if (x23 == 0) goto B19;
        UnityEngine.Camera.WorldToViewportPoint(/* … */);
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        return;

    B23:
        Rendering.LensFlareSettings.getTotalFallOffRate(/* … */);
        // fcmp s8, s0
        if (ArmCondition.MI) goto B22;
        // fcmp s1, s0
        if (ArmCondition.MI) goto B22;
        Rendering.LensFlareSettings.calcDynamicBoostCenter(/* … */);
        Rendering.LensFlareSettings.calcDynamicBoostEdge(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        Rendering.LensFlareSettings.createTotalElements(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, w22
        if (ArmCondition.GE) goto B22;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B22;

    B19:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.forward;
        return;

    B3:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.layer;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.IsExistInstance;
        if (w0 == 0) goto B6;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Rendering.LensFlareManager.RemoveFlare);

    B6:
        return;

    B7:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Rendering.LensFlareSettings.initialize(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.layer;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.IsExistInstance;
        if (w0 == 0) goto B6;
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Rendering.LensFlareManager.AddFlare);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetControlGroupParams(Color color, float intensity)
    {
        return;
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Rendering.LensFlareSettings.initialize);
    }

    private float calcAngleFallOff(Vector3 cameraPosition)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s1, s2
        if (ArmCondition.MI) goto B20;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        // fcmp s2, s1
        // fcmp s2, s3
        // fcmp s2, s1
        if (ArmCondition.HI) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B14:
        return Result();
    }

    private float calcDistanceFallOff(Vector3 cameraPosition, Vector3 cameraForward)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return Result();
    }

    private float calcDynamicBoostCenter(Vector3 lensPosition)
    {
        // fcmp s0, s4
        if (ArmCondition.LE) goto B3;
        // fcmp s3, #0.0
        if (ArmCondition.PL) goto B3;
        // fcmp s0, s1

    B3:
        return Result();
    }

    private float calcDynamicBoostEdge(Vector3 lensPosition)
    {
        // fcmp s0, s5
        if (ArmCondition.LE) goto B16;
        // fcmp s1, s5
        // fcmp s0, s6
        // fcmp s6, s4
        if (ArmCondition.GT) goto B17;
        goto B12;

    B16:
        // fcmp s6, s4
        if (ArmCondition.LE) goto B12;

    B17:
        // fcmp s7, s6
        if (ArmCondition.LE) goto B12;
        // fcmp s7, s6
        if ((w8 & (1UL << 0)) != 0) goto B12;
        // fcmp s1, s7
        // fcmp s0, s5
        if (ArmCondition.MI) goto B9;
        // fcmp s0, s5

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        // fcmp s1, s0

    B11:
        // fcmp s5, s6

    B12:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.AnimationCurve.Evaluate);

    B14:
        return Result();
    }

    private float calcElementAngle(ProFlareElement element, SubElement subElement, Vector3 offset, Vector3 viewFlarePosition)
    {
        if (x2 == 0) goto B4;
        if (x19 == 0) goto B5;

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();

    B7:
        return Result();

    B4:
        if (x19 != 0) goto B8;

    B5:
        UnresolvedCall();
    }

    private Color calcElementColor(ProFlareElement element, SubElement subElement, float boostBrightness, float fadeRate)
    {
        if (x2 == 0) goto B2;
        goto B7;

    B2:
        if (x1 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private Vector3 calcElementOffest(ProFlareElement element, SubElement subElement, Vector3 viewFlarePosition)
    {
        if (x2 == 0) goto B4;
        if (x1 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B6;

    B4:
        if (x1 == 0) goto B8;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private Vector2 calcElementScale(ProFlareElement element, SubElement subElement, float baseScale)
    {
        if (x2 == 0) goto B8;
        if (x1 == 0) goto B9;

    B2:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B10;
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B7;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:

    B7:
        return Result();

    B8:
        if (x1 != 0) goto B2;

    B9:
        UnresolvedCall();
    }

    private float calcOffScreenFade(Vector3 lensPosition)
    {
        // fcmp s0, #0.0
        // fcmp s0, s2
        // fcmp s1, s2
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        // fcmp s0, s5
        // tst w9, #1
        // fcmp s1, s5
        // tst w8, #1
        // fcmp s0, s1
        // fcmp s0, s4
        // fcmp s0, #0.0
        return Result();
    }

    private FlareElementData createElementData(uint flareIndex, Vector4 uvRect, Vector3 viewFlarePosition, float boostBrightness, float fadeRate, float baseScale, ProFlareElement element, SubElement subElement)
    {
        if (x3 == 0) goto B2;
        goto B24;

    B2:
        if (x20 == 0) goto B15;

    B24:
        UnresolvedCall();
        if (x22 == 0) goto B14;
        if (x20 == 0) goto B15;

    B6:
        // fcmp s13, #0.0
        if (ArmCondition.LS) goto B25;
        // fcmp s14, #0.0
        if (ArmCondition.HI) goto B11;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:

    B11:
        if (x22 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B17;

    B14:
        if (x20 != 0) goto B6;

    B15:
        UnresolvedCall();

    B16:

    B17:
        if (x22 != 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        goto B31;

    B20:

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;

    B22:
        UnresolvedCall();

    B31:
        return Result();
    }

    private List<FlareElementData> createElements(uint flareIndex, ProFlareElement element, Vector3 viewFlarePosition, float fadeBrightness, float fadeScale, float boostCenter, float boostEdge)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        // cmp w8, #1
        if (ArmCondition.HI) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        goto B39;

    B12:

    B13:
        return Result();

    B38:
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;

    B7:
        // cmp w8, #0
        // cmp w8, #0

    B39:
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.localScale;

    B42:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (w0 == 0) goto B23;
        // cmp w2, #1
        if (ArmCondition.LT) goto B24;
        System.Array.Clear(/* … */);
        goto B24;

    B23:

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (x24 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B28:
        Rendering.LensFlareSettings.createElementData(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B28;
        goto B33;

    B31:
        Rendering.LensFlareSettings.createElementData(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();

    B33:
        goto B13;

    B34:
        UnresolvedCall();
    }

    private FlareInputData createInputData(Vector3 lensPosition)
    {
        return Result();
    }

    private List<FlareElementData> createTotalElements(uint flareIndex, Vector3 viewFlarePosition, float fadeBrightness, float fadeScale, float boostCenter, float boostEdge)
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

    B2:
        if (x21 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        Rendering.LensFlareSettings.createElements(/* … */);
        if (x1 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B9;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ValueTuple<float, float> getTotalFallOffRate(Vector3 lensPosition, Vector3 cameraPosition, Vector3 cameraForward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s12, #0.0
        // fcmp s12, s13
        // fcmp s11, s13
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        // fcmp s12, s3
        // tst w9, #1
        // fcmp s11, s3
        // tst w8, #1
        // fcmp s5, s3
        // fcmp s1, s2
        // fcmp s1, #0.0

    B16:
        Rendering.LensFlareSettings.calcAngleFallOff(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B12:
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #0
        // cmp w8, #0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public float get_GlobalBrightness()
    {
        return Result();
    }

    public float get_GlobalScale()
    {
        return Result();
    }

    public Color get_GlobalTintColor()
    {
        return Result();
    }

    private void initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B3:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.forward;
        return;

    B15:
        UnresolvedCall();
    }

    private bool isInnerScreen(Vector3 lensPosition)
    {
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B5;
        // fcmp s3, #0.0
        if (ArmCondition.PL) goto B4;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B4;
        // fcmp s0, s1

    B4:
        return Result();

    B5:
        return Result();
    }

    private void setSelfTransform(Transform target)
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.forward;
        return;

    B3:
        UnresolvedCall();
    }

    public void set_GlobalBrightness(float value)
    {
        return;
    }

    public void set_GlobalScale(float value)
    {
        return;
    }

    public void set_GlobalTintColor(Color value)
    {
        return;
    }

}

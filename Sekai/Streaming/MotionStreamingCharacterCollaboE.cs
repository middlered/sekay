// Sekai.Streaming.MotionStreamingCharacterCollaboE
namespace Sekai.Streaming;

class MotionStreamingCharacterCollaboE
{
    static MotionStreamingCharacterCollaboE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        if (x19 == 0) goto B16;
        if (w8 == 0) goto B15;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B15;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B15;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // cmp w8, #4
        if (ArmCondition.LS) goto B15;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B15;
        CallConstructor<UnityEngine.Keyframe>(/* … */);
        // cmp w8, #6
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationCurve>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.AnimationCurve.keys;
        if (x0 == 0) goto B16;
        _ = UnityEngine.AnimationCurve.length;
        if (x19 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.HS) goto B15;
        _ = UnityEngine.Keyframe.time;
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public MotionStreamingCharacterCollaboE()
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

    public override int GetBlendShapeCount()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public override int GetBlendShapeIndex(string name)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Streaming.BlendShapeController.GetBlendShapeIndex);

    B2:
        UnresolvedCall();
    }

    public override float GetBlendShapeWeight(int index)
    {
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if ((w19 & (1UL << 31)) != 0) goto B8;
        if (x0 == 0) goto B9;
        // cmp w8, w19
        if (ArmCondition.LE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public override Transform GetChest()
    {
        return Result();
    }

    public override Transform GetHead()
    {
        return Result();
    }

    public override int GetWinkLeftBlendShapeIndex()
    {
        return Result();
    }

    public override int GetWinkRightBlendShapeIndex()
    {
        return Result();
    }

    private void InitializeRenderers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty(/* … */);
        Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty(/* … */);
        TailCall(Sekai.Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty);
    }

    private void LateUpdate()
    {
        CallIndirect(x9);
        TailCall(Sekai.Streaming.MotionStreamingCharacterCollaboE.UpdateEyeBlink);
    }

    private void OnDisable()
    {
        Streaming.MotionStreamingCharacterBase.SetVisible(/* … */);
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        TailCall(Unresolved);
    }

    private void OnEnable()
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.Streaming.MotionStreamingCharacterCollaboE.InitializeRenderers);

    B2:
        return;
    }

    public override void SetBlendShapeWeight(int index, float weight)
    {
        if (w8 == 0) goto B3;
        if (x19 == 0) goto B12;
        TailCall(Sekai.Streaming.BlendShapeController.SetOverrideBlendShapeWeight);

    B3:
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if ((w20 & (1UL << 31)) != 0) goto B11;
        if (x0 == 0) goto B12;
        // cmp w8, w20
        if (ArmCondition.LE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void SetPose(PoseData sample, PoseData nextSample, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        if (x21 == 0) goto B79;
        if (x8 == 0) goto B79;
        if (x9 == 0) goto B79;
        if (x24 == 0) goto B28;
        if (x8 == 0) goto B79;
        if (x9 == 0) goto B79;
        if (x23 == 0) goto B79;
        _ = Streaming.PoseData.BoneCount;
        _ = Streaming.PoseData.BoneCount;
        // cmp w26, w0
        // cmp w9, w8
        // cmp w27, #1
        if (ArmCondition.LT) goto B53;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x8 == 0) goto B45;
        goto B16;

    B14:
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);

    B15:
        // cmp x27, x26
        if (ArmCondition.EQ) goto B53;

    B16:
        if (x8 == 0) goto B79;
        // cmp x26, x9
        if (ArmCondition.HS) goto B105;
        if ((w23 & (1UL << 31)) != 0) goto B15;
        if (x8 == 0) goto B79;
        // cmp w23, w9
        if (ArmCondition.GE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        if (x25 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        UnityEngine.Quaternion.Lerp(/* … */);
        if (x28 == 0) goto B79;
        UnityEngine.Transform.set_localRotation(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B15;
        _ = UnityEngine.Transform.lossyScale;
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B28:
        if (x22 == 0) goto B79;
        _ = Streaming.PoseData.BoneCount;
        // cmp w8, w0
        // cmp w27, #1
        if (ArmCondition.LT) goto B80;
        if (x8 == 0) goto B72;
        goto B33;

    B32:
        // cmp x27, x22
        if (ArmCondition.EQ) goto B80;

    B33:
        if (x8 == 0) goto B79;
        // cmp x22, x9
        if (ArmCondition.HS) goto B105;
        if ((w23 & (1UL << 31)) != 0) goto B32;
        if (x8 == 0) goto B79;
        // cmp w23, w9
        if (ArmCondition.GE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        if (x25 == 0) goto B79;
        UnityEngine.Transform.set_localRotation(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B32;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x26 == 0) goto B79;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.lossyScale;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);
        goto B32;

    B45:
        if (x9 == 0) goto B79;
        goto B48;

    B47:
        if (x27 == 0) goto B53;

    B48:
        if (x8 == 0) goto B105;
        if ((w10 & (1UL << 31)) != 0) goto B47;
        if (x11 == 0) goto B79;
        // cmp w10, w11
        if (ArmCondition.GE) goto B47;
        goto B79;

    B53:
        if (x23 == 0) goto B79;
        _ = Streaming.PoseData.ShapeCount;
        _ = Streaming.PoseData.ShapeCount;
        // cmp w21, w0
        // cmp w9, w8
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        // cmp w24, #1
        if (ArmCondition.LT) goto B3;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x20 == 0) goto B100;
        if (x22 == 0) goto B103;
        goto B62;

    B61:
        // cmp x24, x21
        if (ArmCondition.EQ) goto B3;

    B62:
        if (x8 == 0) goto B79;
        // cmp x21, x9
        if (ArmCondition.HS) goto B105;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B70;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B70:
        // cmp w23, #0x18
        if (ArmCondition.NE) goto B61;
        goto B61;

    B72:
        if (x9 == 0) goto B79;
        goto B75;

    B74:
        if (x27 == 0) goto B80;

    B75:
        if (x8 == 0) goto B105;
        if ((w10 & (1UL << 31)) != 0) goto B74;
        if (x11 == 0) goto B79;
        // cmp w10, w11
        if (ArmCondition.GE) goto B74;

    B79:
        UnresolvedCall();

    B80:
        if (x22 == 0) goto B79;
        _ = Streaming.PoseData.ShapeCount;
        // cmp w8, w0
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B97;
        // cmp w24, #1
        if (ArmCondition.LT) goto B97;
        if (x20 == 0) goto B100;
        goto B88;

    B87:
        // cmp x24, x22
        if (ArmCondition.EQ) goto B97;

    B88:
        if (x8 == 0) goto B79;
        // cmp x22, x9
        if (ArmCondition.HS) goto B105;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B95;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B95:
        // cmp w23, #0x18
        if (ArmCondition.NE) goto B87;
        goto B87;

    B97:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B99;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B99:
        goto B3;

    B100:
        if (x8 == 0) goto B79;
        if (w8 != 0) goto B79;
        goto B105;

    B103:
        if (x8 == 0) goto B79;
        if (w8 != 0) goto B106;

    B105:
        UnresolvedCall();

    B106:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public override void Setup(bool combined, int id = 0, UnitType unitType = (UnitType)0, StreamingLiveData.CharacterHairSpringBoneGravityData characterHairSpringBoneGravityData)
    {
        // Generated implementations: 4, 344 bytes total.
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
        UnresolvedCall();

    B2:
        Streaming.MotionStreamingCharacterBase.Setup(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B111;
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B27;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x20 == 0) goto B122;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x20 == 0) goto B121;
        if (x0 == 0) goto B121;
        // cmp x8, x9
        if (ArmCondition.NE) goto B123;
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 != 0) goto B9;

    B27:
        UnresolvedCall();
        goto B124;

    B28:

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B37;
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
        if (x20 != 0) goto B125;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B111;
        // cmp w8, #1
        if (x20 == 0) goto B53;
        if (ArmCondition.LT) goto B66;
        goto B43;

    B42:
        // cmp w19, w8
        if (ArmCondition.GE) goto B65;

    B43:
        if (x0 == 0) goto B111;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (x0 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        goto B48;

    B47:
        // cmp x26, x8
        if (ArmCondition.GE) goto B42;

    B48:
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        goto B52;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;

    B52:
        UnresolvedCall();
        goto B47;

    B53:
        if (ArmCondition.LT) goto B111;
        goto B56;

    B55:
        // cmp w19, w8
        if (ArmCondition.GE) goto B65;

    B56:
        if (x0 == 0) goto B111;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (x0 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.LT) goto B55;

    B60:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        // cmp x24, x8
        if (ArmCondition.LT) goto B60;
        goto B55;

    B65:
        if (x20 == 0) goto B111;

    B66:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B69;
        if (x22 != 0) goto B73;
        goto B70;

    B69:
        UnresolvedCall();
        if (x22 != 0) goto B73;

    B70:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B76;
        if (x22 != 0) goto B80;
        goto B77;

    B76:
        UnresolvedCall();
        if (x22 != 0) goto B80;

    B77:
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B80:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x22 != 0) goto B86;
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B86:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B111;
        if (x8 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B111;
        goto B91;

    B90:
        if (x8 == 0) goto B111;

    B91:
        // cmp x26, x8
        if (ArmCondition.GE) goto B103;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B120;
        if (x23 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B120;
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B120;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B90;
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B120;
        goto B90;

    B103:
        if (x8 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B111;

    B106:
        // cmp x22, x8
        if (ArmCondition.GE) goto B112;
        if (x8 == 0) goto B111;
        // cmp x22, x9
        if (ArmCondition.HS) goto B120;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.HS) goto B120;
        if (x19 != 0) goto B106;

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B111;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (w8 == 0) goto B116;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B117;
        goto B119;

    B116:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B119;

    B117:
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B111;
        UnityEngine.Transform.SetParent(/* … */);

    B119:
        Streaming.MotionStreamingCharacterCollaboE.InitializeRenderers(/* … */);
        return;

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        goto B124;

    B122:
        UnresolvedCall();
        goto B124;

    B123:
        UnresolvedCall();

    B124:

    B125:
        UnresolvedCall();
        goto B130;
        goto B130;
        goto B130;
        goto B130;
        goto B130;

    B130:
        // cmp w1, #1
        if (ArmCondition.NE) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B133:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void UpdateEffectRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_position);

    B16:
        UnresolvedCall();
    }

    private void UpdateEyeBlink()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s2, s0
        if (ArmCondition.PL) goto B4;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);

    B4:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        if (w8 != 0) goto B10;
        if (x0 == 0) goto B11;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1

    B10:
        // fcmp s8, s0
        // fcmp s0, s1
        // cmp w8, w9
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

}

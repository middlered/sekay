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
        if (x0 == 0) goto B5;
        TailCall(Sekai.Streaming.BlendShapeController.GetBlendShapeIndex);

    B5:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Streaming.MotionStreamingCharacterCollaboE.InitializeRenderers);

    B2:
        return;
    }

    public override void SetBlendShapeWeight(int index, float weight)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x19 == 0) goto B12;
        TailCall(Sekai.Streaming.BlendShapeController.SetOverrideBlendShapeWeight);

    B3:
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if ((w1 & (1UL << 31)) != 0) goto B11;
        if (x0 == 0) goto B12;
        // cmp w8, w1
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
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B107:
        if ((w8 & (1UL << 0)) != 0) goto B3;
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B28:
        if (x22 == 0) goto B79;
        _ = Streaming.PoseData.BoneCount;
        // cmp w8, w0
        // cmp w26, #1
        if (ArmCondition.LT) goto B80;
        if (x8 == 0) goto B72;
        goto B33;

    B111:
        if (x0 == 0) goto B79;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.lossyScale;
        UnityEngine.Transform.set_position(/* … */);
        UnityEngine.Transform.set_rotation(/* … */);

    B113:
        // cmp x26, x22
        if (ArmCondition.EQ) goto B80;

    B33:
        if (x8 == 0) goto B79;
        // cmp x22, x9
        if (ArmCondition.HS) goto B105;
        if ((w23 & (1UL << 31)) != 0) goto B113;
        if (x8 == 0) goto B79;
        // cmp w23, w9
        if (ArmCondition.GE) goto B113;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        if (x25 == 0) goto B79;
        UnityEngine.Transform.set_localRotation(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B113;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();
        goto B111;

    B45:
        if (x9 == 0) goto B79;
        goto B116;

    B47:
        if (x27 == 0) goto B53;

    B116:
        if (x9 == 0) goto B105;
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
        goto B118;

    B117:
        if (x26 == 0) goto B80;

    B118:
        if (x9 == 0) goto B105;
        if ((w10 & (1UL << 31)) != 0) goto B117;
        if (x11 == 0) goto B79;
        // cmp w10, w11
        if (ArmCondition.GE) goto B117;

    B79:
        UnresolvedCall();

    B80:
        if (x22 == 0) goto B79;
        _ = Streaming.PoseData.ShapeCount;
        // cmp w8, w0
        if (w9 != 0) goto B121;
        UnresolvedCall();

    B121:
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
        if (ArmCondition.EQ) goto B122;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B122:

    B3:
        return;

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
        if ((w8 & (1UL << 0)) != 0) goto B136;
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

    B136:
        Streaming.MotionStreamingCharacterBase.Setup(/* … */);
        if (w9 == 0) goto B140;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B141;

    B138:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B142;
        goto B111;

    B140:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B138;

    B141:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B111;

    B142:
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
        if (x9 == 0) goto B144;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B144:
        UnresolvedCall();
        goto B145;

    B35:

    B145:
        CallIndirect(x9);

    B37:
        if (x20 != 0) goto B172;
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
        if (ArmCondition.LT) goto B152;
        goto B147;

    B42:
        // cmp w19, w8
        if (ArmCondition.GE) goto B151;

    B147:
        if (x0 == 0) goto B111;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (x0 == 0) goto B111;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        goto B48;

    B148:
        // cmp x27, x8
        if (ArmCondition.GE) goto B42;

    B48:
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B148;
        goto B52;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B148;

    B52:
        UnresolvedCall();
        goto B148;

    B53:
        if (ArmCondition.LT) goto B111;
        goto B149;

    B55:
        // cmp w19, w8
        if (ArmCondition.GE) goto B151;

    B149:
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
        // cmp x26, x8
        if (ArmCondition.LT) goto B60;
        goto B55;

    B151:
        if (x20 == 0) goto B111;

    B152:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B154;
        if (x1 != 0) goto B156;
        goto B70;

    B154:
        UnresolvedCall();
        if (x1 != 0) goto B156;

    B70:
        if (w9 != 0) goto B155;
        UnresolvedCall();

    B155:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B156:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B158;
        if (x1 != 0) goto B160;
        goto B77;

    B158:
        UnresolvedCall();
        if (x1 != 0) goto B160;

    B77:
        if (w9 != 0) goto B159;
        UnresolvedCall();

    B159:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B160:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B161;
        UnresolvedCall();

    B161:
        if (x1 != 0) goto B163;
        if (w9 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B163:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B111;
        if (x8 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B111;
        goto B91;

    B165:

    B90:
        if (x8 == 0) goto B111;

    B91:
        // cmp x26, x8
        if (ArmCondition.GE) goto B103;
        UnresolvedCall();
        CallConstructor<Streaming.MotionStreamingCharacterCollaboE.<>c__DisplayClass15_0>(/* … */);
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B168;
        if (x23 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B168;
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.HS) goto B168;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B90;
        if (x8 == 0) goto B111;
        // cmp x26, x9
        if (ArmCondition.LO) goto B165;

    B168:
        UnresolvedCall();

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
        if (ArmCondition.HS) goto B168;
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.HS) goto B168;
        if (x19 != 0) goto B106;

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B111;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (w9 == 0) goto B171;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B117;
        goto B119;

    B171:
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

    B121:
        UnresolvedCall();
        goto B124;

    B122:
        UnresolvedCall();
        goto B124;

    B123:
        UnresolvedCall();

    B124:

    B172:
        UnresolvedCall();
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;

    B175:
        // cmp w1, #1
        if (ArmCondition.NE) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B177:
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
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

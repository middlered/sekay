// Sekai.Streaming.MotionStreamingCharacterSekai
namespace Sekai.Streaming;

class MotionStreamingCharacterSekai
{
    static MotionStreamingCharacterSekai()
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

    public MotionStreamingCharacterSekai()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override int GetBlendShapeCount()
    {
        if (x19 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
    }

    public override int GetBlendShapeIndex(string name)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.Streaming.BlendShapeController.GetBlendShapeIndex);

    B4:
        UnresolvedCall();
    }

    public override float GetBlendShapeWeight(int index)
    {
        if (x20 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w19 & (1UL << 31)) != 0) goto B19;
        if (x0 == 0) goto B20;
        // cmp w8, w19
        if (ArmCondition.LE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;

    B19:
        return Result();

    B20:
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
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty(/* … */);
        Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty(/* … */);
        TailCall(Sekai.Streaming.MotionStreamingCharacterBase.ApplyMaterialProperty);
    }

    private void LateUpdate()
    {
        CallIndirect(x9);
        TailCall(Sekai.Streaming.MotionStreamingCharacterSekai.UpdateEyeBlink);
    }

    private void OnDisable()
    {
        Streaming.MotionStreamingCharacterBase.SetVisible(/* … */);
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B10:
        TailCall(Unresolved);
    }

    private void OnEnable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Streaming.MotionStreamingCharacterSekai.InitializeRenderers);

    B2:
        return;
    }

    public override void SetBlendShapeWeight(int index, float weight)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x19 == 0) goto B12;
        TailCall(Sekai.Streaming.BlendShapeController.SetOverrideBlendShapeWeight);

    B21:
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if ((w1 & (1UL << 31)) != 0) goto B29;
        if (x0 == 0) goto B12;
        // cmp w8, w1
        if (ArmCondition.LE) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;

    B29:
        return;

    B12:
        UnresolvedCall();
    }

    public override void SetPose(PoseData sample, PoseData nextSample, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B108:
        if ((w8 & (1UL << 0)) != 0) goto B100;
        if (x21 == 0) goto B165;
        if (x8 == 0) goto B165;
        if (x9 == 0) goto B165;
        if (x22 == 0) goto B153;
        if (x8 == 0) goto B165;
        if (x9 == 0) goto B165;
        if (x23 == 0) goto B165;
        _ = Streaming.PoseData.BoneCount;
        _ = Streaming.PoseData.BoneCount;
        // cmp w26, w0
        // cmp w9, w8
        // cmp w27, #1
        if (ArmCondition.LT) goto B157;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x8 == 0) goto B155;
        goto B15;

    B13:
        UnityEngine.Quaternion.Lerp(/* … */);
        UnityEngine.Transform.SetLocalPositionAndRotation(/* … */);

    B150:
        // cmp x27, x26
        if (ArmCondition.EQ) goto B157;

    B15:
        if (x8 == 0) goto B165;
        // cmp x26, x9
        if (ArmCondition.HS) goto B106;
        if ((w23 & (1UL << 31)) != 0) goto B150;
        if (x8 == 0) goto B165;
        // cmp w23, w9
        if (ArmCondition.GE) goto B150;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B165;
        if (x25 == 0) goto B165;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B165;
        UnityEngine.Quaternion.Lerp(/* … */);
        if (x28 == 0) goto B165;
        UnityEngine.Transform.set_localRotation(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B150;
        _ = UnityEngine.Transform.lossyScale;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B117;
        _ = UnityEngine.Transform.lossyScale;

    B117:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B153:
        if (x22 == 0) goto B165;
        _ = Streaming.PoseData.BoneCount;
        // cmp w8, w0
        // cmp w26, #1
        if (ArmCondition.LT) goto B166;
        if (x8 == 0) goto B73;
        goto B35;

    B33:
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.Transform.set_localRotation(/* … */);

    B121:
        // cmp x26, x22
        if (ArmCondition.EQ) goto B166;

    B35:
        if (x8 == 0) goto B165;
        // cmp x22, x9
        if (ArmCondition.HS) goto B106;
        if ((w23 & (1UL << 31)) != 0) goto B121;
        if (x8 == 0) goto B165;
        // cmp w23, w9
        if (ArmCondition.GE) goto B121;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B165;
        if (x25 == 0) goto B165;
        UnityEngine.Transform.set_localRotation(/* … */);
        // cmp w8, w23
        if (ArmCondition.NE) goto B121;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();

    B124:
        if (x0 == 0) goto B165;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.lossyScale;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B33;
        _ = UnityEngine.Transform.lossyScale;
        goto B33;

    B155:
        if (x9 == 0) goto B165;
        goto B156;

    B50:
        if (x27 == 0) goto B157;

    B156:
        if (x9 == 0) goto B106;
        if ((w10 & (1UL << 31)) != 0) goto B50;
        if (x11 == 0) goto B165;
        // cmp w10, w11
        if (ArmCondition.GE) goto B50;
        goto B165;

    B157:
        if (x23 == 0) goto B165;
        _ = Streaming.PoseData.ShapeCount;
        _ = Streaming.PoseData.ShapeCount;
        // cmp w21, w0
        // cmp w9, w8
        // cmp w25, #1
        if (ArmCondition.LT) goto B72;
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (x20 == 0) goto B168;
        if (x24 == 0) goto B170;
        goto B62;

    B61:
        // cmp x25, x21
        if (ArmCondition.EQ) goto B72;

    B62:
        if (x8 == 0) goto B165;
        // cmp x21, x9
        if (ArmCondition.HS) goto B106;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B165;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B165;
        CallIndirect(x9);
        if (x0 == 0) goto B165;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B142;
        if (x0 == 0) goto B165;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B142:
        // cmp w23, #0x21
        if (ArmCondition.NE) goto B61;
        goto B61;

    B72:
        goto B99;

    B73:
        if (x9 == 0) goto B165;
        goto B161;

    B134:
        if (x26 == 0) goto B166;

    B161:
        if (x9 == 0) goto B106;
        if ((w10 & (1UL << 31)) != 0) goto B134;
        if (x11 == 0) goto B165;
        // cmp w10, w11
        if (ArmCondition.GE) goto B134;

    B165:
        UnresolvedCall();

    B166:
        if (x22 == 0) goto B165;
        _ = Streaming.PoseData.ShapeCount;
        // cmp w8, w0
        // cmp w24, #1
        if (ArmCondition.LT) goto B97;
        if (x20 == 0) goto B95;
        goto B86;

    B85:
        // cmp x24, x22
        if (ArmCondition.EQ) goto B97;

    B86:
        if (x8 == 0) goto B165;
        // cmp x22, x9
        if (ArmCondition.GE) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B165;
        CallIndirect(x9);
        if (x0 == 0) goto B165;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B143;
        if (x0 == 0) goto B165;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B143:
        // cmp w23, #0x21
        if (ArmCondition.NE) goto B85;
        goto B85;

    B95:
        if (x8 == 0) goto B165;
        // cmp w8, #1
        if (ArmCondition.GE) goto B165;

    B97:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B99;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B99:

    B100:
        return;

    B168:
        if (x8 == 0) goto B165;
        if (w8 != 0) goto B165;
        goto B106;

    B170:
        if (x8 == 0) goto B165;
        if (w8 != 0) goto B107;

    B106:
        UnresolvedCall();

    B107:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public override void Setup(bool combined, int id = 0, UnitType unitType = (UnitType)0, StreamingLiveData.CharacterHairSpringBoneGravityData characterHairSpringBoneGravityData)
    {
        // Generated implementations: 9, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B248;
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

    B248:
        Streaming.MotionStreamingCharacterBase.Setup(/* … */);
        if (w9 == 0) goto B195;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B196;

    B193:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B249;
        goto B140;

    B195:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B193;

    B196:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B140;

    B249:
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
        if (x23 == 0) goto B171;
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
        if (x23 == 0) goto B170;
        if (x0 == 0) goto B170;
        // cmp x8, x9
        if (ArmCondition.NE) goto B172;
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x23 != 0) goto B9;

    B27:
        UnresolvedCall();
        goto B173;

    B28:

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B199;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B199:
        UnresolvedCall();
        goto B200;

    B35:

    B200:
        CallIndirect(x9);

    B37:
        if (x23 != 0) goto B174;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B203;
        if (x1 == 0) goto B43;

    B202:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B46;
        goto B140;

    B203:
        UnresolvedCall();
        if (x1 != 0) goto B202;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B140;

    B46:
        UnresolvedCall();
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B52;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        goto B77;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B48;

    B52:
        if (w8 == 0) goto B205;
        if (x1 != 0) goto B207;
        goto B56;

    B205:
        UnresolvedCall();
        if (x1 != 0) goto B207;

    B56:
        if (w9 != 0) goto B206;
        UnresolvedCall();

    B206:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B207:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B210;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B65;

    B61:
        if (w8 == 0) goto B211;

    B209:
        if (x1 != 0) goto B213;
        goto B69;

    B210:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B61;

    B65:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B209;

    B211:
        UnresolvedCall();
        if (x1 != 0) goto B213;

    B69:
        if (w9 != 0) goto B212;
        UnresolvedCall();

    B212:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B213:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B215;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B216;

    B74:
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:

    B77:
        UnityEngine.Debug.LogError(/* … */);
        goto B169;

    B215:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B74;

    B216:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B82;
        if (x0 != 0) goto B89;
        goto B140;

    B82:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        if (x22 != 0) goto B88;
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B140;

    B89:
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();
        if (w8 == 0) goto B218;
        if (x1 != 0) goto B220;
        goto B93;

    B218:
        UnresolvedCall();
        if (x1 != 0) goto B220;

    B93:
        if (w9 != 0) goto B219;
        UnresolvedCall();

    B219:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B220:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B140;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 == 0) goto B223;
        if (x1 != 0) goto B227;
        goto B224;

    B223:
        UnresolvedCall();
        if (x1 != 0) goto B227;

    B224:
        if (w10 != 0) goto B226;
        UnresolvedCall();

    B226:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B227:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B140;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 == 0) goto B230;
        if (x1 != 0) goto B234;
        goto B231;

    B230:
        UnresolvedCall();
        if (x1 != 0) goto B234;

    B231:
        if (w10 != 0) goto B233;
        UnresolvedCall();

    B233:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B234:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B140;
        if (x8 == 0) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B131;
        goto B119;

    B117:

    B118:
        if (x8 == 0) goto B140;

    B119:
        // cmp x21, x8
        if (ArmCondition.GE) goto B132;
        UnresolvedCall();
        CallConstructor<Streaming.MotionStreamingCharacterSekai.<>c__DisplayClass29_0>(/* … */);
        if (x8 == 0) goto B140;
        // cmp x21, x9
        if (ArmCondition.HS) goto B130;
        if (x27 == 0) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B140;
        // cmp x21, x9
        if (ArmCondition.HS) goto B130;
        if (x8 == 0) goto B140;
        // cmp x21, x9
        if (ArmCondition.HS) goto B130;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B118;
        if (x8 == 0) goto B140;
        // cmp x21, x9
        if (ArmCondition.LO) goto B117;

    B130:
        UnresolvedCall();

    B131:
        // cmp w8, #1
        if (ArmCondition.GE) goto B253;

    B132:
        if (x8 == 0) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B140;

    B135:
        // cmp x21, x8
        if (ArmCondition.GE) goto B252;
        if (x8 == 0) goto B140;
        // cmp x21, x9
        if (ArmCondition.HS) goto B130;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.HS) goto B130;
        if (x20 != 0) goto B135;

    B140:
        UnresolvedCall();

    B252:
        if ((w20 & (1UL << 0)) == 0) goto B156;
        if (x0 == 0) goto B140;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        if (x24 != 0) goto B149;
        if (w9 != 0) goto B148;
        UnresolvedCall();

    B148:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B149:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B140;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B153;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B154;
        goto B156;

    B153:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B156;

    B154:
        if (x22 == 0) goto B140;

    B156:
        _ = UnityEngine.Component.transform;
        Live.Extensions.FindDeep(/* … */);
        if (w8 == 0) goto B240;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B241;
        goto B164;

    B240:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B164;

    B241:
        if ((w8 & (1UL << 0)) != 0) goto B162;
        UnresolvedCall();

    B162:
        if (x20 == 0) goto B140;
        UnityEngine.Transform.set_localPosition(/* … */);

    B164:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B140;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B140;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        _ = UnityEngine.Transform.localScale;
        Streaming.MotionStreamingCharacterSekai.InitializeRenderers(/* … */);

    B169:
        return;

    B170:
        UnresolvedCall();
        goto B173;

    B171:
        UnresolvedCall();
        goto B173;

    B172:
        UnresolvedCall();

    B173:

    B174:
        UnresolvedCall();

    B253:
        UnresolvedCall();
        CallConstructor<Streaming.MotionStreamingCharacterSekai.<>c__DisplayClass29_0>(/* … */);
        if (x8 == 0) goto B140;
        if (w9 == 0) goto B130;
        if (x19 == 0) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;

    B244:
        // cmp w1, #1
        if (ArmCondition.NE) goto B246;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B246:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void UpdateEffectRoot()
    {
        if (x8 == 0) goto B6;
        // cmp w9, w10
        if (ArmCondition.HS) goto B7;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.set_position);

    B6:
        UnresolvedCall();

    B7:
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
        if ((w8 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B11;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1

    B14:
        // fcmp s8, s0
        // fcmp s0, s1
        // cmp w8, w9
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

    public SkinnedMeshRenderer get_BoneMesh()
    {
        return Result();
    }

    public SkinnedMeshRenderer get_FaceMeshRenderer()
    {
        return Result();
    }

    public SkinnedMeshRenderer get_HairMeshRenderer()
    {
        return Result();
    }

    public float get_HeelOffset()
    {
        return Result();
    }

    private void set_BoneMesh(SkinnedMeshRenderer value)
    {
        TailCall(Unresolved);
    }

    public void set_HeelOffset(float value)
    {
        return;
    }

}

// Sekai.Live.OtherMemberScoreUpReferenceRateSkillEffect
namespace Sekai.Live;

class OtherMemberScoreUpReferenceRateSkillEffect
{
    public OtherMemberScoreUpReferenceRateSkillEffect(MasterSkillEffect refelenceSkillEffect, LiveDeckMember refelenceTargetSkill, LiveDeckMember refelenceTargetSkillEncore, LiveDeckData deck, int level, bool isAuto, float factor = 1)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B8;
        CallConstructor<Core.Live.BaseSkillEffect>(/* … */);
        if (x23 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        if (x22 == 0) goto B8;
        Live.OtherMemberScoreUpReferenceRateSkillEffect.GetReferenceTargetSkillEffect(/* … */);
        // fcmp s0, s2
        // fcmp s0, #0.0
        if (x21 == 0) goto B8;
        Live.OtherMemberScoreUpReferenceRateSkillEffect.GetReferenceTargetSkillEffect(/* … */);
        // fcmp s0, s2
        // fcmp s0, #0.0
        return Result();

    B8:
        UnresolvedCall();
    }

    private float CalcReferenceEffectValue(float rawValue)
    {
        // fcmp s0, s2
        // fcmp s0, #0.0
        return Result();
    }

    public override float CalculateAdditiveScore(INote note, LiveScore score)
    {
        return Result();
    }

    public override float CalculateRawScoreFactor(INote note, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.LT) goto B9;

    B8:
        // cmp w8, #0

    B9:
        return Result();

    B10:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.GE) goto B8;
        goto B9;

    B12:
        UnresolvedCall();
    }

    public override float CalculateScoreFactor(INote note, LiveScore score)
    {
        CallIndirect(x9);
        return Result();
    }

    private float GetEffectValue()
    {
        // cmp w8, #0
        return Result();
    }

    public override float GetRawScoreFactor(LiveScore score)
    {
        // cmp w8, #0
        return Result();
    }

    private float GetReferenceTargetSkillEffect(MasterSkill traceSkill, int level, bool isAuto)
    {
        // Generated implementations: 11, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B191;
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

    B191:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B137;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B137;
        if (x21 == 0) goto B137;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x24 != 0) goto B192;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B192:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B196;
        if (w8 == 0) goto B16;
        if (x24 != 0) goto B195;
        goto B194;

    B16:
        UnresolvedCall();
        if (x24 != 0) goto B195;

    B194:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B195:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B196:
        if (w8 == 0) goto B24;
        if (x25 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x25 != 0) goto B28;

    B25:
        if (w9 != 0) goto B197;
        UnresolvedCall();

    B197:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B200;
        if (w8 == 0) goto B33;
        if (x25 != 0) goto B199;
        goto B34;

    B33:
        UnresolvedCall();
        if (x25 != 0) goto B199;

    B34:
        if (w9 != 0) goto B198;
        UnresolvedCall();

    B198:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B199:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B200:
        if (w8 == 0) goto B203;
        if (x26 != 0) goto B207;
        goto B204;

    B203:
        UnresolvedCall();
        if (x26 != 0) goto B207;

    B204:
        if (w9 != 0) goto B206;
        UnresolvedCall();

    B206:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B207:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        if (w8 == 0) goto B212;
        if (x26 != 0) goto B37;
        goto B213;

    B212:
        UnresolvedCall();
        if (x26 != 0) goto B37;

    B213:
        if (w9 != 0) goto B215;
        UnresolvedCall();

    B215:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B38:
        if (w8 == 0) goto B41;
        if (x26 != 0) goto B45;
        goto B42;

    B41:
        UnresolvedCall();
        if (x26 != 0) goto B45;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B216;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B216:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w9 & (1UL << 0)) != 0) goto B217;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B217:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B66;

    B73:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B218:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B75:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if ((w9 & (1UL << 0)) != 0) goto B219;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B219:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B75;

    B82:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B220:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B84:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;
        if ((w9 & (1UL << 0)) != 0) goto B221;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B89;
        goto B90;

    B221:
        if ((w9 & (1UL << 0)) != 0) goto B90;

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B84;

    B91:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B222:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B93:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if ((w9 & (1UL << 0)) != 0) goto B223;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B98;
        goto B99;

    B223:
        if ((w9 & (1UL << 0)) != 0) goto B99;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B93;

    B100:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B224:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B105;

    B102:

    B103:

    B104:

    B105:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B133;
        if ((w9 & (1UL << 0)) != 0) goto B225;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B110;
        goto B226;

    B225:
        if ((w9 & (1UL << 0)) != 0) goto B226;

    B110:
        UnresolvedCall();

    B226:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B135;
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #6
        if (ArmCondition.GT) goto B234;
        // cmp w8, #3
        if (ArmCondition.LO) goto B237;
        if (w0 != 0) goto B105;
        if (x23 != 0) goto B232;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B232:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B105;
        // cmp w9, #1
        if (ArmCondition.NE) goto B105;
        goto B104;

    B234:
        // cmp w0, #7
        if (ArmCondition.EQ) goto B239;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B242;
        // cmp w0, #9
        if (ArmCondition.NE) goto B105;

    B237:
        if (x22 != 0) goto B116;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B116:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B102;
        goto B136;

    B239:
        if (w24 == 0) goto B105;
        if (x22 != 0) goto B127;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B127:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B102;
        goto B140;

    B242:
        if (x22 != 0) goto B131;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B131:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B138;
        goto B103;

    B133:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B134:
        return Result();

    B135:
        UnresolvedCall();
        goto B141;

    B136:
        UnresolvedCall();
        goto B141;

    B137:
        UnresolvedCall();

    B138:
        UnresolvedCall();
        goto B141;

    B139:
        UnresolvedCall();
        goto B141;

    B140:
        UnresolvedCall();

    B141:
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B172;
        goto B176;
        goto B181;
        goto B186;
        goto B244;
        goto B172;
        goto B176;
        goto B181;
        goto B186;

    B244:
        // cmp w1, #1
        if (ArmCondition.NE) goto B247;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B134;
        UnresolvedCall();

    B247:
        UnresolvedCall();
        goto B190;

    B172:
        // cmp w1, #1
        if (ArmCondition.NE) goto B175;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B224;
        UnresolvedCall();

    B175:
        UnresolvedCall();
        goto B190;

    B176:
        // cmp w1, #1
        if (ArmCondition.NE) goto B180;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B222;
        goto B188;

    B180:
        UnresolvedCall();
        goto B190;

    B181:
        // cmp w1, #1
        if (ArmCondition.NE) goto B185;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B220;
        goto B188;

    B185:
        UnresolvedCall();
        goto B190;

    B186:
        // cmp w1, #1
        if (ArmCondition.NE) goto B189;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B218;

    B188:
        UnresolvedCall();

    B189:
        UnresolvedCall();

    B190:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override float GetScoreFactor(LiveScore score)
    {
        CallIndirect(x9);
        return Result();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

}

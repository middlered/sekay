// Sekai.Live.OtherMemberScoreUpReferenceRateSkillEffect
namespace Sekai.Live;

class OtherMemberScoreUpReferenceRateSkillEffect
{
    public OtherMemberScoreUpReferenceRateSkillEffect(MasterSkillEffect refelenceSkillEffect, LiveDeckMember refelenceTargetSkill, LiveDeckMember refelenceTargetSkillEncore, LiveDeckData deck, int level, bool isAuto, float factor = 1)
    {
        // Generated implementations: 1, 40 bytes total.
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
        // fcmp s0, s3
        // fcmp s0, #0.0
        if (x21 == 0) goto B8;
        Live.OtherMemberScoreUpReferenceRateSkillEffect.GetReferenceTargetSkillEffect(/* … */);
        // fcmp s0, s3
        // fcmp s0, #0.0
        return Result();

    B8:
        UnresolvedCall();
    }

    public override float CalculateAdditiveScore(INote note, LiveScore score)
    {
        return Result();
    }

    public override float CalculateScoreFactor(INote note, LiveScore score)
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

    private float GetEffectValue()
    {
        // cmp w8, #0
        return Result();
    }

    private float GetReferenceTargetSkillEffect(MasterSkill traceSkill, int level, bool isAuto)
    {
        // Generated implementations: 11, 420 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B137;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B137;
        if (x21 == 0) goto B137;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x24 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (w8 == 0) goto B16;
        if (x24 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x24 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B21:
        if (w8 == 0) goto B24;
        if (x25 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x25 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        if (w8 == 0) goto B33;
        if (x25 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x25 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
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
        if (ArmCondition.LT) goto B55;
        if (w8 == 0) goto B50;
        if (x26 != 0) goto B54;
        goto B51;

    B50:
        UnresolvedCall();
        if (x26 != 0) goto B54;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B55:
        if (w8 == 0) goto B58;
        if (x26 != 0) goto B62;
        goto B59;

    B58:
        UnresolvedCall();
        if (x26 != 0) goto B62;

    B59:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B65:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B70:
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

    B74:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B75:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B79:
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

    B83:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B84:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B89;
        goto B90;

    B88:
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

    B92:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B93:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if ((w9 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B98;
        goto B99;

    B97:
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

    B101:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B105;

    B102:

    B103:

    B104:

    B105:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B133;
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B110;
        goto B111;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B111;

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B135;
        _ = MasterSkillEffect.SkillEffectType;
        // cmp w0, #9
        if (ArmCondition.HI) goto B105;
        TailJumpIndirect(x9);
        if (x26 != 0) goto B116;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B116:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B102;
        goto B136;
        if (x27 != 0) goto B120;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B120:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B139;
        if (x8 == 0) goto B105;
        // cmp w9, #1
        if (ArmCondition.NE) goto B105;
        goto B104;
        if (w8 == 0) goto B105;
        if (x26 != 0) goto B127;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B127:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B102;
        goto B140;
        if (x26 != 0) goto B131;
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
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B168;
        goto B172;
        goto B176;
        goto B181;
        goto B186;
        goto B168;
        goto B172;
        goto B176;
        goto B181;
        goto B186;

    B168:
        // cmp w1, #1
        if (ArmCondition.NE) goto B171;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B134;
        UnresolvedCall();

    B171:
        UnresolvedCall();
        goto B190;

    B172:
        // cmp w1, #1
        if (ArmCondition.NE) goto B175;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B101;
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
        if (x23 == 0) goto B92;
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
        if (x23 == 0) goto B83;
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
        if (x23 == 0) goto B74;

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
        // cmp w8, #0
        return Result();
    }

    public override SkillType get_Type()
    {
        return Result();
    }

}

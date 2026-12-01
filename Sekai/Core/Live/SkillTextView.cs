// Sekai.Core.Live.SkillTextView
namespace Sekai.Core.Live;

class SkillTextView
{
    public SkillTextView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Live.SkillTextViewAnimation.Clear);

    B5:
        UnresolvedCall();
    }

    public void Execute(LiveScore score, bool isEncore = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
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

    B17:
        if (x8 == 0) goto B14;
        if (x10 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;

    B21:
        if (x11 == 0) goto B14;
        if (ArmCondition.NE) goto B21;

    B6:
        if (x9 == 0) goto B7;
        // cmp w10, #1
        if (ArmCondition.NE) goto B63;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B14;
        if (x25 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B1:
        if (x22 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B14;
        // cmp w24, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B1;

    B33:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s0, s9
        // fcmp s0, #0.0
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B35;

    B53:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x8 != 0) goto B12;
        goto B14;

    B55:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B71;

    B7:
        if (x8 == 0) goto B14;

    B63:
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;

    B66:
        Core.Live.SkillTextView.GetValueFromEffect(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B66;
        if (x8 != 0) goto B12;
        goto B14;

    B69:
        if (x8 == 0) goto B14;

    B12:
        Core.Live.SkillTextView.SetSkillEffectText(/* … */);
        if (x0 == 0) goto B14;
        Core.Live.SkillTextViewAnimation.Execute(/* … */);
        return;

    B14:
        UnresolvedCall();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private float GetValueFromEffect(BaseSkillEffect effect, LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.LE) goto B33;
        // cmp w8, #6
        if (ArmCondition.HS) goto B9;

    B5:
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        CallIndirect(x9);

    B8:
        return Result();

    B33:
        if (w0 == 0) goto B37;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        return Result();

    B37:
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B8;
        // cmp w10, w9
        if (ArmCondition.LO) goto B30;
        // cmp x8, x1
        if (ArmCondition.NE) goto B30;
        return Result();

    B9:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B11:
        if (w8 == 0) goto B27;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public void SetReferenceThumbnail(Sprite sprite, Sprite encoreSprite, CardRarityType rarityTpe, float sizeRatio)
    {
        if (x0 == 0) goto B3;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Live.SkillTextViewThumbnail.Initialize);

    B3:
        UnresolvedCall();
    }

    public void SetSkillEffectText(SkillSpriteType type, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B55;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B54;
        // cmp w20, #2
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B7:
        if (w8 == 0) goto B29;

    B8:
        System.Math.Round(/* … */);
        if (x19 != 0) goto B57;
        goto B52;

    B54:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B12:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B24;

    B13:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B36;
        goto B26;

    B55:
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B17:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B33;

    B18:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B46;
        goto B35;

    B20:
        if (x0 == 0) goto B52;
        TailCall(TMPro.TMP_Text.SetText);

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B13;

    B24:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B37;

    B26:
        // tst x8, #1
        goto B38;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B18;

    B33:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B47;

    B35:
        // tst x8, #1
        goto B48;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B29:
        UnresolvedCall();
        System.Math.Round(/* … */);
        if (x19 == 0) goto B52;

    B57:
        goto B50;

    B36:
        goto B38;

    B37:

    B38:
        // fcmp d0, d1
        // fcmp s0, s1
        if (ArmCondition.MI) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        // fcmp s0, s1

    B44:
        if (x0 == 0) goto B52;
        goto B51;

    B46:
        goto B48;

    B47:

    B48:
        if (x19 == 0) goto B52;
        // fcmp d0, d2

    B50:

    B51:
        TailCall(TMPro.TMP_Text.SetText);

    B52:
        UnresolvedCall();
    }

    public void SetThumbnail(Sprite sprite, CardRarityType rarityTpe, float sizeRatio)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Live.SkillTextViewThumbnail.Initialize);

    B4:
        UnresolvedCall();
    }

    public void SetThumbnailFrameColor(Color color)
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B7:
        UnresolvedCall();
    }

    public void Setup(int cardId, int index, bool isNormalIllust, int actorNum, string userId, SkillData skillData, int eventId)
    {
        // Generated implementations: 1, 44 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        if (w23 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (x8 == 0) goto B35;
        // cmp w10, w11
        // cmp w10, #0
        // cmp w10, w11
        if (ArmCondition.HS) goto B36;
        if (x9 == 0) goto B35;
        // cmp w11, w12
        // cmp w11, #0
        // cmp w11, w12
        if (ArmCondition.HS) goto B36;
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (x0 == 0) goto B35;
        Core.Live.SkillTextViewSkillTypeSprite.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterCard(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x22 == 0) goto B35;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B19;
        if (w20 != 0) goto B19;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B20;

    B19:

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B28;
        if (x21 == 0) goto B29;

    B24:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B32;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        goto B33;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B25;

    B32:

    B33:
        if (x0 == 0) goto B35;
        Core.Live.SkillTextViewAnimation.Initialize(/* … */);
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public int get_ActorNum()
    {
        return Result();
    }

    public int get_CardId()
    {
        return Result();
    }

    public int get_Index()
    {
        return Result();
    }

    public bool get_IsNormalIllust()
    {
        return Result();
    }

    public Nullable<bool> get_IsReferenceSkillTargetIllustNormal()
    {
        return Result();
    }

    public Nullable<bool> get_IsReferenceSkillTargetIllustNormalForEncore()
    {
        return Result();
    }

    public Nullable<int> get_ReferenceSkillTargetCardId()
    {
        return Result();
    }

    public Nullable<int> get_ReferenceSkillTargetCardIdForEncore()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    private void set_ActorNum(int value)
    {
        return;
    }

    private void set_CardId(int value)
    {
        return;
    }

    private void set_Index(int value)
    {
        return;
    }

    private void set_IsNormalIllust(bool value)
    {
        return;
    }

    private void set_IsReferenceSkillTargetIllustNormal(Nullable<bool> value)
    {
        return;
    }

    private void set_IsReferenceSkillTargetIllustNormalForEncore(Nullable<bool> value)
    {
        return;
    }

    private void set_ReferenceSkillTargetCardId(Nullable<int> value)
    {
        return;
    }

    private void set_ReferenceSkillTargetCardIdForEncore(Nullable<int> value)
    {
        return;
    }

    private void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}

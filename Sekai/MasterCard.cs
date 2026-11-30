// Sekai.MasterCard
namespace Sekai;

class MasterCard
{
    public MasterCard()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        // Generated implementations: 3, 84 bytes total.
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

    B2:
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #4
        if (ArmCondition.HI) goto B5;
        TailJumpIndirect(x10);
        goto B14;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;
        goto B14;
        goto B14;
        goto B22;

    B14:
        goto B22;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B16:
        if (w8 == 0) goto B8;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B67;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B67;
        // cmp w8, #1
        if (x20 == 0) goto B81;
        if (x21 == 0) goto B89;
        if (x22 == 0) goto B97;
        if (ArmCondition.LT) goto B106;
        goto B76;

    B74:
        UnresolvedCall();

    B75:
        // cmp w25, w8
        if (ArmCondition.GE) goto B106;

    B76:
        if (x23 == 0) goto B67;
        _ = MasterCardParameter.CardParameterType;
        if (w8 == 0) goto B74;
        _ = MasterCardParameter.CardParameterType;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B74;
        _ = MasterCardParameter.CardParameterType;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B74;
        goto B75;

    B81:
        if (ArmCondition.LT) goto B106;
        goto B84;

    B26:
        if (x22 == 0) goto B67;

    B27:
        UnresolvedCall();

    B83:
        // cmp w25, w8
        if (ArmCondition.GE) goto B106;

    B84:
        if (x23 == 0) goto B67;
        _ = MasterCardParameter.CardParameterType;
        if (w0 == 0) goto B26;
        _ = MasterCardParameter.CardParameterType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B87;
        if (x21 != 0) goto B27;
        goto B67;

    B87:
        _ = MasterCardParameter.CardParameterType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B83;
        goto B67;

    B89:
        if (ArmCondition.LT) goto B106;
        goto B93;

    B91:
        if (x22 == 0) goto B67;

    B39:
        UnresolvedCall();

    B92:
        // cmp w25, w8
        if (ArmCondition.GE) goto B106;

    B93:
        if (x23 == 0) goto B67;
        _ = MasterCardParameter.CardParameterType;
        if (w0 == 0) goto B91;
        _ = MasterCardParameter.CardParameterType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B67;
        _ = MasterCardParameter.CardParameterType;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B39;
        goto B92;

    B97:
        if (ArmCondition.LT) goto B106;
        goto B101;

    B99:
        UnresolvedCall();

    B100:
        // cmp w25, w8
        if (ArmCondition.GE) goto B106;

    B101:
        if (x23 == 0) goto B67;
        _ = MasterCardParameter.CardParameterType;
        if (w0 == 0) goto B67;
        _ = MasterCardParameter.CardParameterType;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B99;
        _ = MasterCardParameter.CardParameterType;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B99;
        goto B100;

    B106:
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        if (x24 != 0) goto B49;
        if (w9 != 0) goto B108;
        UnresolvedCall();

    B108:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B67;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 == 0) goto B53;
        if (x23 != 0) goto B57;
        goto B54;

    B53:
        UnresolvedCall();
        if (x23 != 0) goto B57;

    B54:
        if (w9 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B67;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 == 0) goto B61;
        if (x21 != 0) goto B65;
        goto B62;

    B61:
        UnresolvedCall();
        if (x21 != 0) goto B65;

    B62:
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B65:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B67;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B67:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public ArchiveDisplayType get_ArchiveDisplayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public CardAttributeType get_AttributeType()
    {
        return Result();
    }

    public bool get_HasSpecialTrainingSkill()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        return Result();
    }

    public bool get_IsOnlyAfterTraining()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

    public IReadOnlyDictionary<CardParameterType, MasterCardParameter[]> get_MasterCardParametersMap()
    {
        return Result();
    }

    public CardRarityFilterType get_RarityFilterType()
    {
        return Result();
    }

    public CardRarityType get_RarityType()
    {
        return Result();
    }

    public DateTime get_ReleaseAtTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

    public UnitType get_SupportUnitType()
    {
        return Result();
    }

    private void set_AttributeType(CardAttributeType value)
    {
        return;
    }

    private void set_RarityFilterType(CardRarityFilterType value)
    {
        return;
    }

    private void set_RarityType(CardRarityType value)
    {
        return;
    }

    private void set_SupportUnitType(UnitType value)
    {
        return;
    }

}

// Sekai.ThirdPartyExtentions.DebugOptionBase<object>
namespace Sekai.ThirdPartyExtentions;

class DebugOptionBase<object>
{
    static DebugOptionBase()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 != 0) goto B6;
        goto B56;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;

    B6:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B53:
        return Result();

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B55:
        UnresolvedCall();
        return Result();

    B56:
        UnresolvedCall();
    }

    public DebugOptionBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.ThirdPartyExtentions.DebugOptionBase<object>.InitProperty);
    }

    void Sekai_ThirdPartyExtentions_DebugOptionBase_object___ExportProperty (Sekai_ThirdPartyExtentions_DebugOptionBase_T__o* __this, System_String_o* name, const MethodInfo_1E69310* method) // Native signature
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B3;
        System.String.Concat(/* … */);
        if (x0 == 0) goto B29;
        System.Reflection.PropertyInfo.GetValue(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w0 == 0) goto B13;
        if (x21 == 0) goto B29;
        // cmp x8, x9
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        goto B22;

    B13:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        // cmp w22, w8
        if (ArmCondition.NE) goto B26;

    B19:
        if (x21 == 0) goto B29;
        // cmp x8, x9
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();

    B22:
        System.Int32.ToString(/* … */);
        goto B28;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B19;

    B26:
        if (x21 == 0) goto B29;
        CallIndirect(x9);

    B28:
        UnityEngine.PlayerPrefs.SetString(/* … */);
        UnityEngine.PlayerPrefs.Save(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    void Sekai_ThirdPartyExtentions_DebugOptionBase_object___ExportProperty (Sekai_ThirdPartyExtentions_DebugOptionBase_T__o* __this, const MethodInfo_1E69240* method) // Native signature
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ThirdPartyExtentions.DebugOptionBase<object>.ExportProperty(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B6:
        return;
    }

    void Sekai_ThirdPartyExtentions_DebugOptionBase_object___ImportProperty (Sekai_ThirdPartyExtentions_DebugOptionBase_T__o* __this, System_String_o* name, const MethodInfo_1E68868* method) // Native signature
    {
        ThirdPartyExtentions.DebugOptionBase<object>.ImportPropertyValue(/* … */);
        return;
    }

    void Sekai_ThirdPartyExtentions_DebugOptionBase_object___ImportProperty (Sekai_ThirdPartyExtentions_DebugOptionBase_T__o* __this, const MethodInfo_1E68780* method) // Native signature
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        ThirdPartyExtentions.DebugOptionBase<object>.ImportPropertyValue(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B6:
        return;
    }

    private void ImportPropertyValue(string name)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B115;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B109;
        System.String.Concat(/* … */);
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B109;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        if (x0 == 0) goto B115;
        CallIndirect(x9);
        if (x0 == 0) goto B115;
        CallIndirect(x9);
        if (w0 == 0) goto B15;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B109;
        if (x0 == 0) goto B115;
        CallIndirect(x9);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Enum.ToObject(/* … */);
        if (x0 == 0) goto B109;
        if (x0 != 0) goto B107;
        goto B115;

    B15:
        if (x0 == 0) goto B115;
        CallIndirect(x9);
        if (x0 == 0) goto B115;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B20:
        // cmp w22, w8
        if (ArmCondition.NE) goto B27;

    B21:
        System.Byte.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B24:
        if (w8 == 0) goto B19;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B26:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B21;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B30:
        // cmp w22, w8
        if (ArmCondition.NE) goto B37;

    B31:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B34:
        if (w8 == 0) goto B29;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B36:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B31;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B40:
        // cmp w22, w8
        if (ArmCondition.NE) goto B47;

    B41:
        System.UInt32.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B44:
        if (w8 == 0) goto B39;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B46:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B41;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;

    B50:
        // cmp w22, w8
        if (ArmCondition.NE) goto B57;

    B51:
        System.Int64.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B54:
        if (w8 == 0) goto B49;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B56:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B51;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        if (w8 != 0) goto B65;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B60:
        // cmp w22, w8
        if (ArmCondition.NE) goto B67;

    B61:
        System.UInt64.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B64:
        if (w8 == 0) goto B59;

    B65:
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B66:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B61;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B78;

    B70:
        // cmp w22, w8
        if (ArmCondition.NE) goto B79;

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        System.Boolean.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B76:
        if (w8 == 0) goto B69;

    B77:
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B78:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B71;

    B79:
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if (w8 != 0) goto B87;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B88;

    B82:
        // cmp w22, w8
        if (ArmCondition.NE) goto B89;

    B83:
        System.Single.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B86:
        if (w8 == 0) goto B81;

    B87:
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B88:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B83;

    B89:
        if ((w8 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        if (w8 != 0) goto B97;

    B91:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B98;

    B92:
        // cmp w22, w8
        if (ArmCondition.NE) goto B99;

    B93:
        System.Double.TryParse(/* … */);
        if (w0 == 0) goto B109;
        UnresolvedCall();
        if (x20 != 0) goto B106;
        goto B115;

    B96:
        if (w8 == 0) goto B91;

    B97:
        if ((w8 & (1UL << 0)) != 0) goto B92;

    B98:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B93;

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();
        if (w8 != 0) goto B111;

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B112;

    B102:
        // cmp w22, w8
        if (ArmCondition.NE) goto B113;

    B103:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B109;
        if (x0 == 0) goto B115;
        System.Reflection.PropertyInfo.GetValue(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B115;

    B106:

    B107:

    B108:
        System.Reflection.PropertyInfo.SetValue(/* … */);

    B109:
        return;

    B110:
        if (w8 == 0) goto B101;

    B111:
        if ((w8 & (1UL << 0)) != 0) goto B102;

    B112:
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.EQ) goto B103;

    B113:
        if (x0 == 0) goto B115;
        goto B108;

    B115:
        UnresolvedCall();
    }

    protected void InitProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B16;
        // cmp w23, #1
        if (ArmCondition.LT) goto B10;
        if (x0 == 0) goto B16;
        System.Array.Clear(/* … */);
        System.Array.Clear(/* … */);

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B14;

    B12:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B13:
        // cmp w23, w8
        if (ArmCondition.GE) goto B17;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Type.GetProperty(/* … */);
        System.Reflection.PropertyInfo.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 != 0) goto B12;

    B16:
        UnresolvedCall();

    B17:
        ThirdPartyExtentions.DebugOptionBase<object>.ImportProperty(/* … */);

    B18:
        return;
    }

    protected virtual void ResetProperty()
    {
        return;
    }

    public static T get_Current()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (x20 == 0) goto B12;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B16:
        if (w8 == 0) goto B25;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;
    }

    protected virtual List<string> get_PropertySaveList()
    {
        return Result();
    }

}

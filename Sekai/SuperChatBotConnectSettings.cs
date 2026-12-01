// Sekai.SuperChatBotConnectSettings
namespace Sekai;

class SuperChatBotConnectSettings
{
    public SuperChatBotConnectSettings()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        TailCall(Sekai.SuperChatBotConnectSettings.InitializeVlTypeDropDown);
    }

    private void InitializeVlTypeDropDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B65;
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

    B65:
        if (w9 == 0) goto B69;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B70;

    B67:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;
        goto B53;

    B69:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B67;

    B70:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B53;

    B7:
        _ = System.Array.Length;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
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
        if (x21 == 0) goto B49;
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
        if (x0 == 0) goto B48;
        // cmp x8, x9
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.UI.Dropdown.OptionData>(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B27:
        UnresolvedCall();
        goto B52;

    B28:

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B72;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B72:
        UnresolvedCall();
        goto B73;

    B35:

    B73:
        CallIndirect(x9);

    B37:
        if (x21 != 0) goto B54;
        if (x0 == 0) goto B53;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        if (w0 == 0) goto B43;
        // cmp w2, #1
        if (ArmCondition.LT) goto B44;
        System.Array.Clear(/* … */);
        goto B44;

    B43:

    B44:
        if (x0 == 0) goto B53;
        _ = UnityEngine.UI.Dropdown.options;
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.UI.Dropdown.RefreshShownValue(/* … */);
        return;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IncludePaidUser()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_MatchingName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = SuperChatBotConnectSettings.VlType;
        // cmp w0, #2
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_MaxGroupCount()
    {
        if (x8 == 0) goto B3;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.FormatException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_ScheduleId()
    {
        if (x8 == 0) goto B3;
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.FormatException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public SuperChatBotConnectSettings.VirtualLiveType get_VlType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Dropdown.options;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

}

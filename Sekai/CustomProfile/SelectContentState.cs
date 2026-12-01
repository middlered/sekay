// Sekai.CustomProfile.SelectContentState
namespace Sekai.CustomProfile;

class SelectContentState
{
    public SelectContentState(ScreenLayerCustomProfileCardEditor owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private ProfileContentViewBase CreateContent(SelectContentInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        // cmp w20, #5
        if (ArmCondition.GT) goto B47;
        // cmp w20, #2
        if (ArmCondition.LE) goto B54;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B68;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #5
        if (ArmCondition.NE) goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CustomProfile.CustomProfileUtility.InstantiateCardMemberContent(/* … */);

    B28:
        return Result();

    B47:
        // cmp w20, #8
        if (ArmCondition.LE) goto B59;
        // cmp w20, #9
        if (ArmCondition.EQ) goto B71;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #0xb
        if (ArmCondition.NE) goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CustomProfile.CustomProfileUtility.InstantiateStampContent(/* … */);
        return Result();

    B54:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #2
        if (ArmCondition.NE) goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        goto B75;

    B59:
        // cmp w20, #6
        if (ArmCondition.EQ) goto B65;
        // cmp w20, #8
        if (ArmCondition.NE) goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        goto B75;

    B4:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        CustomProfile.CustomProfileUtility.InstantiateGeneralContent(/* … */);
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        return Result();

    B65:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        CustomProfile.CustomProfileUtility.InstantiateHonorContent(/* … */);
        return Result();

    B68:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        goto B75;

    B71:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        CustomProfile.CustomProfileUtility.InstantiateShapeContent(/* … */);
        return Result();

    B9:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:

    B75:
        CustomProfile.CustomProfileUtility.InstantiateImageContent(/* … */);
        return Result();

    B12:
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        CustomProfile.CustomProfileUtility.InstantiateCollectionContent(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        // Generated implementations: 2, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B35;
        CustomProfile.ScreenLayerCustomProfileCardEditor.RemoveScreenEditParameterIfActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B37;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (x9 != 0) goto B16;
        goto B19;

    B15:
        if (x9 == 0) goto B19;

    B16:

    B17:
        // cmp x11, x23
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B37;
        goto B35;

    B21:
        CallIndirect(x8);
        if (x8 == 0) goto B35;

    B37:
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B33;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B26:
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 != 0) goto B32;
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.PushBackButtonCallback);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DeselectCategoryButton(/* … */);
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B30;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B12;
        goto B29;

    B11:
        CallIndirect(x8);
        if (x8 == 0) goto B29;

    B12:
        if (x20 == 0) goto B29;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B30;
        goto B29;

    B19:
        CallIndirect(x8);
        if (x8 == 0) goto B29;

    B30:
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B22:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(Unresolved);

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}

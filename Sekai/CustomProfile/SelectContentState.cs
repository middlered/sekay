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
        // cmp w8, #0xa
        if (ArmCondition.HI) goto B8;
        TailJumpIndirect(x10);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        CustomProfile.CustomProfileUtility.InstantiateGeneralContent(/* … */);
        if (x0 == 0) goto B38;
        CallIndirect(x9);

    B8:
        return Result();
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B27;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CustomProfile.CustomProfileUtility.InstantiateHonorContent(/* … */);
        goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B27;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B27;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CustomProfile.CustomProfileUtility.InstantiateCardMemberContent(/* … */);
        goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        CustomProfile.CustomProfileUtility.InstantiateImageContent(/* … */);

    B28:
        return Result();
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CustomProfile.CustomProfileUtility.InstantiateShapeContent(/* … */);
        goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CustomProfile.CustomProfileUtility.InstantiateCollectionContent(/* … */);
        goto B28;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CustomProfile.CustomProfileUtility.InstantiateStampContent(/* … */);
        goto B28;

    B38:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        // Generated implementations: 2, 244 bytes total.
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
        if (x21 == 0) goto B22;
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
        if (x8 != 0) goto B22;
        goto B35;

    B21:
        CallIndirect(x8);
        if (x8 == 0) goto B35;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B33;

    B25:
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
        if (x20 == 0) goto B20;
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
        if (x8 != 0) goto B20;
        goto B29;

    B19:
        CallIndirect(x8);
        if (x8 == 0) goto B29;

    B20:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B22:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(Unresolved);

    B27:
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

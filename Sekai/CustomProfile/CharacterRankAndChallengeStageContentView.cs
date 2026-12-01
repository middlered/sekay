// Sekai.CustomProfile.CharacterRankAndChallengeStageContentView
namespace Sekai.CustomProfile;

class CharacterRankAndChallengeStageContentView
{
    public CharacterRankAndChallengeStageContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    private void OnChangeTab(int tabIndex)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.CustomProfile.CharacterRankAndChallengeStageContentView.SetUpChallengeStage);

    B2:
        TailCall(Sekai.CustomProfile.CharacterRankAndChallengeStageContentView.SetUpCharacterRank);
    }

    public override void Release()
    {
        return;
    }

    public void SetEnableVerticalScroll(bool vertical)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void SetUpChallengeStage()
    {
        // Generated implementations: 4, 120 bytes total.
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

    B2:
        if (x0 == 0) goto B80;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B80;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B7;

    B5:

    B6:
        ProfileRankAndStage.Setup(/* … */);

    B7:
        if (x20 == 0) goto B72;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x20 == 0) goto B74;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B75;
        // cmp w10, w9
        if (ArmCondition.LO) goto B71;
        // cmp x8, x1
        if (ArmCondition.NE) goto B71;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B76;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B77;
        _ = ProfileRankAndStage.CharacterId;
        if (x21 == 0) goto B73;
        if (x8 == 0) goto B33;
        if (x22 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B39;
        if (x22 != 0) goto B43;
        goto B40;

    B33:
        if (x8 == 0) goto B78;
        if (x22 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B45;
        if (x22 != 0) goto B49;
        goto B46;

    B38:
        goto B52;

    B39:
        UnresolvedCall();
        if (x22 != 0) goto B43;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B52;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B51;

    B45:
        UnresolvedCall();
        if (x22 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B52;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B51:

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();

    B116:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B117:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        goto B6;

    B61:
        UnresolvedCall();
        if (x0 == 0) goto B69;

    B118:
        if (x9 == 0) goto B119;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B119:
        UnresolvedCall();
        goto B120;

    B67:

    B120:
        CallIndirect(x9);

    B69:
        if (x19 != 0) goto B81;
        return;

    B71:
        UnresolvedCall();
        goto B79;

    B72:
        UnresolvedCall();
        goto B79;

    B73:
        UnresolvedCall();
        goto B79;

    B74:
        UnresolvedCall();
        goto B79;

    B75:
        UnresolvedCall();
        goto B79;

    B76:
        UnresolvedCall();
        goto B79;

    B77:
        UnresolvedCall();
        goto B79;

    B78:
        UnresolvedCall();

    B79:

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;

    B121:
        // cmp w1, #1
        if (ArmCondition.NE) goto B123;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B118;
        goto B69;

    B123:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetUpCharacterRank()
    {
        // Generated implementations: 2, 72 bytes total.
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

    B2:
        if (x0 == 0) goto B52;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B52;
        UnityEngine.Transform.GetEnumerator(/* … */);
        if (x0 == 0) goto B45;
        goto B7;

    B6:
        if (x20 == 0) goto B45;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B74;

    B20:

    B74:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B50;
        // cmp w10, w9
        if (ArmCondition.LO) goto B44;
        // cmp x8, x1
        if (ArmCondition.NE) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B48;
        _ = ProfileRankAndStage.CharacterId;
        if (x21 == 0) goto B49;
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        ProfileRankAndStage.Setup(/* … */);
        goto B6;

    B30:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        ProfileRankAndStage.Setup(/* … */);
        goto B6;

    B33:

    B34:
        UnresolvedCall();
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B78;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B78:
        UnresolvedCall();
        goto B79;

    B40:

    B79:
        CallIndirect(x9);

    B42:
        if (x19 != 0) goto B53;
        return;

    B44:
        UnresolvedCall();
        goto B51;

    B45:
        UnresolvedCall();
        goto B51;

    B46:
        UnresolvedCall();
        goto B51;

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        goto B34;

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x8 == 0) goto B18;

    B11:
        UnresolvedCall();
        CustomProfile.CharacterRankAndChallengeStageContentView.SetUpCharacterRank(/* … */);
        if (x0 == 0) goto B18;
        UI.UIPartsTabGroup.Setup(/* … */);
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition);

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x8 == 0) goto B18;

    B11:
        UnresolvedCall();
        CustomProfile.CharacterRankAndChallengeStageContentView.SetUpCharacterRank(/* … */);
        if (x0 == 0) goto B18;
        UI.UIPartsTabGroup.Setup(/* … */);
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition);

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public override bool get_Interactable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    public override bool get_Rotatable()
    {
        return Result();
    }

    public override void set_Interactable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

}

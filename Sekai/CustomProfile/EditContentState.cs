// Sekai.CustomProfile.EditContentState
namespace Sekai.CustomProfile;

class EditContentState
{
    public EditContentState(ScreenLayerCustomProfileCardEditor owner)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void BackTopState()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ChangeStateTo);

    B2:
        UnresolvedCall();
    }

    private void CalcHorizontalSnapMoveTarget(ref Vector3 editTargetPosition, Vector3 eidtTargetOffset, Vector3 targetPosition, ref bool isSnap, ref Vector3 snapMinPosition, ref Vector3 snapMaxPosition)
    {
        if (w8 != 0) goto B3;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B3;

    B3:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B5;
        // fcmp s0, s3
        // fcmp s1, s4
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s1, s4
        // fcmp s2, s5

    B5:
        return;
    }

    private void CalcVericalSnapMoveTarget(ref Vector3 editTargetPosition, Vector3 eidtTargetOffset, Vector3 targetPosition, ref bool isSnap, ref Vector3 snapMinPosition, ref Vector3 snapMaxPosition)
    {
        if (w8 != 0) goto B3;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B3;

    B3:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B5;
        // fcmp s0, s3
        // fcmp s1, s4
        // fcmp s2, s5
        // fcmp s0, s3
        // fcmp s1, s4
        // fcmp s2, s5

    B5:
        return;
    }

    private bool CanSnapMove(Vector3 delta)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (w8 != 0) goto B12;
        goto B11;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        // fcmp s0, s1
        return Result();

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B12;
        goto B11;
    }

    private bool CanSnapRotation(float sqrDeltaAngle)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (w8 != 0) goto B12;
        goto B11;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        // fcmp s0, s8
        return Result();

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B12;
        goto B11;
    }

    public void ChangeEditTargetTo(ProfileContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CustomProfile.ScreenLayerCustomProfileCardEditor.SelectEditTarget(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.TryGetActiveDialog<object>(/* … */);
        if (w0 == 0) goto B12;
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CustomProfile.CustomProfileEditParameterSubWindow.ChangeEditTarget(/* … */);
        return;

    B12:
        if (x0 == 0) goto B14;
        CustomProfile.ScreenLayerCustomProfileCardEditor.RemoveScreenEditParameterIfActive(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private Vector3 ClampPositionInProfileCard(Vector3 position, RectTransform target, Vector2 offset)
    {
        if (x1 == 0) goto B5;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B5;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRect;
        if (x0 == 0) goto B5;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, s2
        // fcmp s1, s2
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.pivot;
        // fcmp s1, s3
        // fcmp s2, s0
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ClearLatestContent()
    {
        TailCall(Unresolved);
    }

    public void DeselectEditTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DeselectEditTarget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B5:
        UnresolvedCall();
    }

    public void ExecuteEditCommandBy(EditCommandType command)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0xa
        if (ArmCondition.HI) goto B73;
        TailJumpIndirect(x10);
        if (x19 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.MoveCommand>(/* … */);
        goto B65;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B79;
        if (x20 == 0) goto B127;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B110;

    B12:
        goto B111;
        if (x19 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.RotationCommand>(/* … */);
        goto B65;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B81;
        if (x20 == 0) goto B127;
        if (x8 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.HS) goto B112;

    B21:
        goto B113;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;

    B25:
        if (x0 == 0) goto B127;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.PlacedContentCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B40;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B25;
        goto B38;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;

    B34:
        if (ArmCondition.MI) goto B40;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B34;

    B38:
        if (x22 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.ChangeLayerCommand>(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand(/* … */);

    B40:
        // cmp w8, #4
        if (ArmCondition.LO) goto B71;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B71;
        goto B73;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B127;
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B71;
        if (x21 == 0) goto B127;
        goto B61;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B127;
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B71;
        if (x21 == 0) goto B127;

    B61:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        UnresolvedCall();
        CallConstructor<CustomProfile.ChangeLayerCommand>(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand(/* … */);
        goto B71;
        if (x19 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.InverseCommand>(/* … */);

    B65:

    B66:

    B67:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DestroyContentInCard(/* … */);

    B71:
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateHierarchy(/* … */);

    B73:
        return;
        if (w8 == 0) goto B83;
        if (w8 == 0) goto B84;

    B76:
        if (w8 == 0) goto B85;

    B77:
        if (x8 != 0) goto B86;
        goto B127;

    B79:
        if (x20 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.ScaleCommand>(/* … */);
        goto B66;

    B81:
        if (x20 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.ScaleAndRotationCommand>(/* … */);
        goto B66;

    B83:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B84:
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B85:
        UnresolvedCall();
        if (x8 == 0) goto B127;

    B86:
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetAllValidateContents(/* … */);
        if (x0 == 0) goto B127;
        // cmp w20, w8
        if (ArmCondition.LE) goto B104;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        CallIndirect(x9);
        // cmp w0, #0xa
        if (ArmCondition.NE) goto B107;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B73;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetAllValidateContents(/* … */);
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        CustomProfile.CustomProfileUtility.GetValidateRemainCollectionResources(/* … */);
        if (x8 == 0) goto B127;
        if (x8 == 0) goto B117;
        // cmp w10, w12
        if (ArmCondition.LO) goto B101;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B114;

    B101:
        // cmp w10, w12
        if (ArmCondition.LO) goto B103;
        // cmp x9, x11
        if (ArmCondition.EQ) goto B115;

    B103:
        goto B117;

    B104:
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpneMaxPlaceContentCountDialog);

    B107:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B127;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateContentToCard);

    B110:
        // cmp x10, x9

    B111:
        UnresolvedCall();
        CallConstructor<CustomProfile.TextScaleCommand>(/* … */);
        goto B67;

    B112:
        // cmp x10, x9

    B113:
        UnresolvedCall();
        CallConstructor<CustomProfile.TextScaleAndRotationCommand>(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand(/* … */);
        TailCall(Sekai.CustomProfile.EditContentState.UpdateCachedFontSizeIfEditTargetIsText);

    B114:
        goto B117;

    B115:
        if (x8 == 0) goto B127;

    B117:
        if (x0 == 0) goto B127;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B73;
        if (x8 == 0) goto B127;
        // cmp w8, #1
        if (ArmCondition.LT) goto B124;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateContentToCard(/* … */);
        goto B73;

    B124:
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        CustomProfile.CustomProfileUtility.OpenCollectionUseLimitDialog(/* … */);
        goto B73;

    B127:
        UnresolvedCall();
    }

    public ProfileContentViewBase GetPlacedContentInCardOf(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf);

    B2:
        UnresolvedCall();
    }

    public HashSet<int> GetPressMenuTagFingerSet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x20 == 0) goto B14;
        goto B7;

    B5:
        _ = UnityEngine.Touch.fingerId;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        // cmp x22, x8
        if (ArmCondition.GE) goto B20;

    B7:
        if (x8 == 0) goto B22;
        // cmp x22, x9
        if (ArmCondition.HS) goto B13;
        _ = UnityEngine.Touch.position;
        if (x21 == 0) goto B22;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B22;
        // cmp x22, x9
        if (ArmCondition.LO) goto B5;

    B13:
        UnresolvedCall();

    B14:

    B15:
        if (x8 == 0) goto B22;
        // cmp x23, x9
        if (ArmCondition.HS) goto B13;
        _ = UnityEngine.Touch.position;
        if (x21 == 0) goto B22;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        if (w8 != 0) goto B21;
        // cmp x23, x8
        if (ArmCondition.LT) goto B15;

    B20:
        return Result();

    B21:
        if (x8 != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        // cmp w23, w9
        if (ArmCondition.HS) goto B13;
        _ = UnityEngine.Touch.fingerId;
        UnresolvedCall();
    }

    public Touch GetTouch(Touch[] touches, int fingerId)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B6;
        // cmp x23, w8, sxtw
        if (ArmCondition.LT) goto B3;

    B5:
        return Result();

    B6:
        // cmp w23, w8
        if (ArmCondition.HS) goto B9;
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private bool IsSnapMoveCandidate(float delta)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        if (w8 == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        // fcmp s0, s8
        if (ArmCondition.LE) goto B13;

    B5:
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        // fcmp s0, s8
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.GT) goto B5;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        goto B8;
    }

    private bool IsSnappingRotation(Vector3 eulerAngles, float offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B5;

    B4:
        // fcmp s8, s0
        if (ArmCondition.GT) goto B4;

    B5:
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        UnresolvedCall();
        // fcmp s0, s3
        // fcmp s2, s0
        return Result();

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        goto B12;
    }

    public void OnEnter()
    {
        // Generated implementations: 5, 84 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B86;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x8 == 0) goto B86;
        CustomProfile.EditContentState.UpdateFrameViewLayout(/* … */);

    B17:
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B26;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        if (x11 == 0) goto B86;
        if (x0 == 0) goto B86;
        CustomProfile.FrameViewController.SetForceButtonScale(/* … */);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B86;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (x21 == 0) goto B86;
        if (x0 == 0) goto B86;
        // cmp w20, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.NoInputState>(/* … */);
        if (x21 == 0) goto B86;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B86;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.MultiInputState>(/* … */);
        if (x21 == 0) goto B86;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B86;
        // cmp w24, w8
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B86;
        // cmp x24, x8
        if (ArmCondition.HS) goto B87;
        if (x27 == 0) goto B86;
        // cmp x24, x8
        if (ArmCondition.HS) goto B87;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B41;

    B48:
        CustomProfile.EditContentState.UpdateValidateFingers(/* … */);
        if (x8 == 0) goto B86;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        if (x8 == 0) goto B86;

    B52:
        // cmp x24, x10
        if (ArmCondition.GE) goto B58;
        // cmp x24, x10
        if (ArmCondition.GE) goto B58;
        if (x10 == 0) goto B86;
        // cmp x24, x11
        if (ArmCondition.HS) goto B87;
        UnresolvedCall();
        if (x8 != 0) goto B52;
        goto B86;

    B58:
        if (x8 == 0) goto B86;
        // cmp w8, #2
        if (ArmCondition.GE) goto B66;
        if (x0 == 0) goto B86;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 != 0) goto B68;
        goto B86;

    B63:
        if (x0 == 0) goto B86;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 != 0) goto B68;
        goto B86;

    B66:
        if (x0 == 0) goto B86;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 == 0) goto B86;

    B68:
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B86;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B86;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B86;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B86;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B86;
        UnresolvedCall();
        CustomProfile.EditContentState.UpdateSubEditUIPosition(/* … */);
        return;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B53;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B53;

    B29:
        // cmp x8, x11
        if (ArmCondition.GE) goto B32;
        if (x9 != 0) goto B29;
        goto B53;

    B32:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        if (x23 == 0) goto B53;
        UnresolvedCall();
        if (w0 == 0) goto B44;
        // cmp w2, #1
        if (ArmCondition.LT) goto B45;
        System.Array.Clear(/* … */);
        goto B45;

    B44:

    B45:
        UnresolvedCall();
        if (x22 == 0) goto B53;
        UnresolvedCall();
        if (w0 == 0) goto B49;
        // cmp w2, #1
        if (ArmCondition.LT) goto B50;
        System.Array.Clear(/* … */);
        goto B50;

    B49:

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        return;

    B53:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B78;

    B4:
        // cmp x21, x10
        // ccmp x21, x11, #0, lt
        if (ArmCondition.GE) goto B9;
        if (x10 == 0) goto B78;
        // cmp x21, x11
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        if (x8 != 0) goto B4;
        goto B78;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B78;
        // cmp w23, w8
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B78;
        // cmp x21, x8
        if (ArmCondition.HS) goto B79;
        if (x24 == 0) goto B78;
        // cmp x21, x8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B14;

    B21:
        CustomProfile.EditContentState.UpdateValidateFingers(/* … */);
        if (x0 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B78;

    B26:
        // cmp w8, #1
        if (ArmCondition.LE) goto B30;
        if (x0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        if (x0 == 0) goto B78;

    B30:
        // cmp w8, #1
        if (ArmCondition.GE) goto B70;
        if (x0 == 0) goto B78;
        goto B63;

    B33:
        if (x0 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B37:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w25
        if (ArmCondition.EQ) goto B58;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B37;

    B39:
        goto B60;

    B40:
        if (x0 == 0) goto B78;
        goto B44;

    B42:

    B43:
        _ = UnityEngine.Touch.phase;
        // cmp w0, #0
        if (x0 == 0) goto B78;

    B44:
        // cmp w20, w8
        if (ArmCondition.GE) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B48:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w28
        if (ArmCondition.EQ) goto B51;
        // cmp x27, w8, sxtw
        if (ArmCondition.LT) goto B48;
        goto B42;

    B51:
        // cmp w27, w8
        if (ArmCondition.HS) goto B79;
        goto B43;

    B53:
        if ((w24 & (1UL << 0)) == 0) goto B56;
        if (x0 == 0) goto B78;
        goto B68;

    B56:
        if (x0 == 0) goto B78;
        goto B63;

    B58:
        // cmp w24, w8
        if (ArmCondition.HS) goto B79;

    B60:
        _ = UnityEngine.Touch.phase;
        if (w8 == 0) goto B66;
        if (x0 == 0) goto B78;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B70;
        if (x0 == 0) goto B78;
        goto B69;

    B66:
        if (x0 == 0) goto B78;

    B68:

    B69:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B70:
        if (x8 == 0) goto B78;
        if (w8 == 0) goto B74;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B75;
        goto B77;

    B74:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B77;

    B75:
        if (x0 == 0) goto B78;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Update(/* … */);

    B77:
        CustomProfile.EditContentState.UpdateSubEditUIPosition(/* … */);
        return;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
    }

    public void ScreenPointToLocalPointInContent(Vector2 inputScreenPoint, out Vector2 localPoint)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        _ = ScreenManager.RenderCamera;
        if (x0 == 0) goto B10;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle);

    B10:
        UnresolvedCall();
    }

    private bool ShouldUpdateHierarchy(EditCommandType command)
    {
        // cmp w1, #0xa
        // ccmp w8, #4, #0, ne
        return Result();
    }

    private Quaternion SnapedRotation(Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (w8 == 0) goto B10;
        if (w8 == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        // fcmp s0, s3
        TailCall(UnityEngine.Quaternion.Internal_FromEulerRad);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    public void UpdateCachedFontSizeIfEditTargetIsText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateFrameViewLayout(ProfileContentViewBase editTarget)
    {
        if (x0 == 0) goto B26;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localScale;
        if (x20 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.IgnoreInverseScale;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localPosition;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.localRotation;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(Sekai.CustomProfile.FrameViewController.SetOptionButtonRotation);

    B26:
        UnresolvedCall();
    }

    public void UpdateLatestRaycastHitContent(Vector2 screenPosition)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B15;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x0 == 0) goto B27;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B12;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = CustomProfile.FrameViewController.IsSelectedAnythingIgnoreLock;
        if (w0 == 0) goto B16;

    B12:

    B13:
        UnresolvedCall();

    B14:

    B15:
        return;

    B16:
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        goto B14;

    B25:
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B13;

    B27:
        UnresolvedCall();
    }

    public void UpdateMoveWithSnap(Vector3 currentPosition, Vector3 prevPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B219;
        // cmp w8, #5
        if (ArmCondition.LT) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B219;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B219;

    B9:
        // cmp w20, w23
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B9;
        goto B219;

    B12:
        if (x0 == 0) goto B219;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.UseSnaoControl;
        if (w0 == 0) goto B20;
        CustomProfile.EditContentState.CanSnapMove(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B219;
        goto B31;

    B20:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B219;

    B24:
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);

    B28:
        return;

    B29:

    B30:
        if (x0 == 0) goto B219;

    B31:
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.PlacedContentCount;
        // cmp w0, #2
        if (ArmCondition.LT) goto B65;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.PlacedContentCount;
        // cmp w23, w0
        if (ArmCondition.GE) goto B65;
        if (x0 == 0) goto B219;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf(/* … */);
        if (w8 == 0) goto B38;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        goto B39;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B39:
        if (x24 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B30;
        _ = CustomProfile.ProfileContentViewBase.Visible;
        if (w0 == 0) goto B30;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (w8 == 0) goto B45;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        goto B46;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B46:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x24 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B58;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B59;

    B56:
        // fcmp s9, s0
        // fcmp s11, s1
        // fcmp s13, s0
        // fcmp s12, s1
        if (w8 != 0) goto B61;
        goto B60;

    B58:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 != 0) goto B56;

    B59:
        if (w8 != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B63;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B63:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B29;
        goto B29;

    B65:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B69;
        // tst w20, #0xff
        if (ArmCondition.EQ) goto B69;
        // tst w21, #0xff
        if (ArmCondition.NE) goto B72;
        goto B73;

    B69:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B83;
        // tst w20, #0xff
        if (ArmCondition.EQ) goto B92;

    B71:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B73;

    B72:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B110;

    B73:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.IgnoreInverseScale;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRect;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRect;
        if (w22 == 0) goto B87;
        // tst w20, #0xff
        if (ArmCondition.NE) goto B110;
        goto B102;

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B90;
        // fcmp s11, s0
        // fcmp s12, s1
        // fcmp s14, s0
        // fcmp s12, s1
        goto B91;

    B87:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // fcmp s12, s0
        // fcmp s11, s0
        // cmp w0, #0
        if ((w21 & (1UL << 0)) == 0) goto B98;
        // tst w20, #0xff
        if (ArmCondition.NE) goto B110;
        goto B102;

    B90:

    B91:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B71;

    B92:
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B96;

    B96:
        // tst w21, #0xff
        if (ArmCondition.NE) goto B72;
        goto B73;

    B98:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B101;
        // fcmp s11, s0
        // fcmp s14, s0
        // tst w20, #0xff
        if (ArmCondition.NE) goto B110;
        goto B102;

    B101:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B110;

    B102:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B104;

    B104:
        if ((w20 & (1UL << 0)) == 0) goto B106;
        goto B110;

    B106:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B108;
        goto B109;

    B108:

    B109:

    B110:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        // cmp w0, w20, uxtb
        if (ArmCondition.NE) goto B129;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        // cmp w0, w21, uxtb
        if (ArmCondition.NE) goto B129;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if ((w0 & (1UL << 0)) != 0) goto B122;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if (w0 == 0) goto B163;

    B122:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if (w0 == 0) goto B162;
        if (w8 == 0) goto B168;
        if (w8 == 0) goto B169;

    B127:
        if (w8 == 0) goto B170;

    B128:
        goto B172;

    B129:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        // tst w20, #0xff
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        // tst w21, #0xff
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if ((w0 & (1UL << 0)) != 0) goto B139;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if (w0 == 0) goto B152;

    B139:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        // cmp w0, w20, uxtb
        if (ArmCondition.EQ) goto B143;

    B143:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        // cmp w0, w21, uxtb
        if (ArmCondition.EQ) goto B147;

    B147:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        UnityEngine.Transform.set_localPosition(/* … */);
        // tst w21, #0xff
        if (ArmCondition.NE) goto B155;
        goto B158;

    B152:
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B158;

    B155:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.UpdateVericalLine(/* … */);

    B158:
        // tst w20, #0xff
        if (ArmCondition.EQ) goto B28;

    B159:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.UpdateHorizontalLine(/* … */);
        goto B28;

    B162:
        goto B191;

    B163:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 != 0) goto B24;
        goto B219;

    B168:
        UnresolvedCall();
        if (w8 != 0) goto B127;

    B169:
        UnresolvedCall();
        if (w8 != 0) goto B128;

    B170:
        UnresolvedCall();
        if (w8 != 0) goto B172;
        UnresolvedCall();

    B172:
        if (w8 != 0) goto B174;
        UnresolvedCall();

    B174:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B181;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        goto B188;

    B181:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if ((w0 & (1UL << 0)) != 0) goto B188;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);

    B188:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.UpdateVericalLine(/* … */);

    B191:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if (w0 == 0) goto B198;
        if (w8 == 0) goto B199;
        if (w8 == 0) goto B200;

    B196:
        if (w8 == 0) goto B201;

    B197:
        goto B203;

    B198:
        goto B28;

    B199:
        UnresolvedCall();
        if (w8 != 0) goto B196;

    B200:
        UnresolvedCall();
        if (w8 != 0) goto B197;

    B201:
        UnresolvedCall();
        if (w8 != 0) goto B203;
        UnresolvedCall();

    B203:
        if (w8 != 0) goto B205;
        UnresolvedCall();

    B205:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B212;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);
        goto B159;

    B212:
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if ((w0 & (1UL << 0)) != 0) goto B159;
        if (x8 == 0) goto B219;
        if (x0 == 0) goto B219;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B219;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B159;

    B219:
        UnresolvedCall();
    }

    public void UpdatePrevInputInfo()
    {
        if (x8 == 0) goto B7;

    B2:
        // cmp x20, x10
        if (ArmCondition.GE) goto B8;
        // cmp x20, x10
        if (ArmCondition.GE) goto B8;
        if (x10 == 0) goto B7;
        // cmp x20, x11
        if (ArmCondition.HS) goto B9;
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateRotationWithSnap(ProfileContentViewBase target, Vector3 currentVector, Vector3 prevVector)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CustomProfile.CustomProfileUtility.CalcDeltaRotationValueFrom(/* … */);
        if (x0 == 0) goto B60;
        // cmp w8, #5
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B60;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B60;

    B9:
        // cmp w21, w24
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B9;
        goto B60;

    B13:
        if (x0 == 0) goto B60;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.UseSnaoControl;
        if (w0 == 0) goto B30;
        CustomProfile.EditContentState.CanSnapRotation(/* … */);
        if (w0 == 0) goto B30;
        if (x19 == 0) goto B60;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        CustomProfile.EditContentState.IsSnappingRotation(/* … */);
        if (w0 == 0) goto B37;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapRotationLine;
        if ((w0 & (1UL << 0)) != 0) goto B25;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.rotation;
        CustomProfile.EditContentState.SnapedRotation(/* … */);
        if (x21 == 0) goto B60;
        UnityEngine.Transform.set_rotation(/* … */);

    B25:
        if (x8 == 0) goto B60;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.localPosition;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;
        _ = UnityEngine.Transform.rotation;
        if (x21 == 0) goto B60;
        CustomProfile.ProfileCardWorkSpaceView.EnableRotationLine(/* … */);
        goto B45;

    B30:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        if (x19 == 0) goto B60;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;

    B35:
        UnityEngine.Transform.Rotate(/* … */);

    B36:
        CustomProfile.EditContentState.UpdateScreenEditParametersIfActive(/* … */);
        return;

    B37:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapRotationLine;
        if (w0 == 0) goto B41;
        goto B45;

    B41:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;
        UnityEngine.Transform.Rotate(/* … */);

    B45:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapRotationLine;
        if (w0 == 0) goto B36;
        if (w8 == 0) goto B53;
        if (w8 == 0) goto B54;

    B50:
        if (w8 == 0) goto B55;

    B51:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B36;
        goto B56;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B55:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B36;

    B56:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B60;
        goto B35;

    B60:
        UnresolvedCall();
    }

    public void UpdateScale(ProfileContentViewBase target, Vector3 currentVector, Vector3 prevVector, bool isGesture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B43;
        CallIndirect(x9);
        // cmp w8, #9
        // ccmp w21, #0, #0, eq
        if (ArmCondition.EQ) goto B7;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        CustomProfile.CustomProfileUtility.CalcDeltaScaleValueFrom(/* … */);
        goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        CustomProfile.CustomProfileUtility.CalcDeltaConvertibleScaleValueFrom(/* … */);

    B10:
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B44;
        if (w8 == 0) goto B45;

    B13:
        if (w8 == 0) goto B46;

    B14:
        // fcmp s10, s12
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B39;
        // cmp w11, w10
        if (ArmCondition.LO) goto B43;
        // cmp x9, x8
        if (ArmCondition.NE) goto B43;
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B43;
        if (w8 == 0) goto B52;
        if (w8 == 0) goto B53;

    B20:
        if (w8 == 0) goto B54;

    B21:
        if (w8 == 0) goto B55;

    B22:
        if (w8 == 0) goto B56;

    B23:
        if (w8 == 0) goto B57;

    B24:
        if (w8 == 0) goto B58;

    B25:
        if (w8 == 0) goto B59;

    B26:
        if (w8 == 0) goto B60;

    B27:
        // fcmp s8, #0.0
        if (w8 == 0) goto B61;
        if (w8 == 0) goto B62;

    B29:
        if (w8 == 0) goto B63;

    B30:
        if (w8 == 0) goto B64;

    B31:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 == 0) goto B65;
        if (w8 == 0) goto B66;

    B33:
        if (w8 == 0) goto B67;

    B34:
        if (w8 == 0) goto B68;

    B35:
        // fcmp s8, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = CustomProfile.TextContentView.ActivateTextMesh;
        if (x0 == 0) goto B43;
        TMPro.TMP_Text.set_fontSize(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        goto B51;

    B39:
        CallIndirect(x9);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        // cmp w22, #9
        if (ArmCondition.NE) goto B47;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CustomProfile.CustomProfileUtility.ClampShapeScale(/* … */);
        if (x21 != 0) goto B50;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B46:
        UnresolvedCall();
        goto B14;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        CustomProfile.CustomProfileUtility.ClampScale(/* … */);
        if (x21 == 0) goto B43;

    B50:
        UnityEngine.Transform.set_localScale(/* … */);

    B51:
        CustomProfile.EditContentState.UpdateScreenEditParametersIfActive(/* … */);
        return;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B56:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B60:
        UnresolvedCall();
        goto B27;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B64:
        UnresolvedCall();
        goto B31;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B68:
        UnresolvedCall();
        goto B35;
    }

    public void UpdateScreenEditParametersIfActive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.TryGetActiveDialog<object>(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        CustomProfile.CustomProfileEditParameterSubWindow.UpdateParameters(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void UpdateSelectStatus()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateSelectContentStatus);

    B2:
        UnresolvedCall();
    }

    private void UpdateSubEditUIPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B54;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B54;
        CustomProfile.EditContentState.UpdateFrameViewLayout(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s1
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B54;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B25:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.Screen.width;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B54;
        _ = UnityEngine.RectTransform.anchorMin;
        _ = UnityEngine.Screen.width;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B41;

    B32:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        CustomProfile.EditTargetUtilityButtonGroup.ChangePlaceType(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x11 != 0) goto B49;
        goto B54;

    B41:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        CustomProfile.EditTargetUtilityButtonGroup.ChangePlaceType(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x11 == 0) goto B54;

    B49:
        if (x11 == 0) goto B54;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CustomProfile.EditContentState.ClampPositionInProfileCard(/* … */);
        if (x20 == 0) goto B54;
        TailCall(UnityEngine.Transform.set_localPosition);

    B54:
        UnresolvedCall();
    }

    private void UpdateValidateFingers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CustomProfile.EditContentState.GetPressMenuTagFingerSet(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        // cmp w8, #1
        if (ArmCondition.GE) goto B9;
        goto B19;

    B8:
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B9:
        if (x20 == 0) goto B20;
        goto B12;

    B11:
        // cmp x22, x8
        if (ArmCondition.GE) goto B19;

    B12:
        if (x8 == 0) goto B21;
        // cmp x22, x9
        if (ArmCondition.HS) goto B23;
        _ = UnityEngine.Touch.fingerId;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B21;
        // cmp x22, x9
        if (ArmCondition.HS) goto B23;
        _ = UnityEngine.Touch.fingerId;
        if (x21 == 0) goto B21;
        UnresolvedCall();
        goto B11;

    B19:
        return;

    B20:
        if (x8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w9 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        _ = UnityEngine.Touch.fingerId;
        UnresolvedCall();
    }

    public float get_CachedTextFontSize()
    {
        return Result();
    }

    public EditTargetUtilityButtonGroup get_EditButtonGroup()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public ProfileContentViewBase get_EditTarget()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public FrameViewController get_FrameViewController()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IgnoreOpenParameterEditControl()
    {
        return Result();
    }

    public bool get_IsLatestInputOnlyHitEmptySpace()
    {
        return Result();
    }

    public ProfileContentViewBase get_LatestInputHitContent()
    {
        return Result();
    }

    public int get_PlacedContentCount()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.get_PlacedContentCount);

    B2:
        UnresolvedCall();
    }

    public Touch[] get_PrevTouches()
    {
        return Result();
    }

    public int get_TouchCount()
    {
        return Result();
    }

    public Touch[] get_Touches()
    {
        return Result();
    }

    public bool get_UseSnapControl()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.get_UseSnaoControl);

    B2:
        UnresolvedCall();
    }

    public List<int> get_ValidateFingers()
    {
        return Result();
    }

    public ProfileCardWorkSpaceView get_WorkSpaceView()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_CachedTextFontSize(float value)
    {
        return;
    }

    public void set_IgnoreOpenParameterEditControl(bool value)
    {
        return;
    }

    private void set_IsLatestInputOnlyHitEmptySpace(bool value)
    {
        return;
    }

    private void set_LatestInputHitContent(ProfileContentViewBase value)
    {
        TailCall(Unresolved);
    }

    private void set_PrevTouches(Touch[] value)
    {
        TailCall(Unresolved);
    }

    private void set_TouchCount(int value)
    {
        return;
    }

    private void set_Touches(Touch[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ValidateFingers(List<int> value)
    {
        TailCall(Unresolved);
    }

}

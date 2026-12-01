// Sekai.CustomProfile.EditContentState
namespace Sekai.CustomProfile;

class EditContentState
{
    public EditContentState(ScreenLayerCustomProfileCardEditor owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void BackTopState()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ChangeStateTo);

    B5:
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
        if (w8 == 0) goto B19;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B16:
        if (w9 == 0) goto B21;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B18:
        if (w8 == 0) goto B22;

    B12:
        // fcmp s0, s1
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B20:
        UnresolvedCall();
        if (w9 != 0) goto B17;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        goto B12;
    }

    private bool CanSnapRotation(float sqrDeltaAngle)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B19;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B16:
        if (w9 == 0) goto B21;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B18:
        if (w8 == 0) goto B22;

    B12:
        // fcmp s0, s8
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B20:
        UnresolvedCall();
        if (w9 != 0) goto B17;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        goto B12;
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
        if ((w8 & (1UL << 0)) != 0) goto B129;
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

    B129:
        if (ArmCondition.LE) goto B142;
        // cmp w20, #8
        if (ArmCondition.GT) goto B154;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B31;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B168;
        // cmp w20, #8
        if (ArmCondition.NE) goto B181;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B127;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B43;
        if (x21 == 0) goto B127;
        goto B61;

    B142:
        // cmp w20, #2
        if (ArmCondition.LE) goto B159;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B13;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #5
        if (ArmCondition.NE) goto B181;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;

    B149:
        if (x0 == 0) goto B127;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.PlacedContentCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B179;
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B149;
        goto B38;

    B154:
        // cmp w20, #9
        if (ArmCondition.EQ) goto B63;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B176;
        // cmp w20, #0xb
        if (ArmCondition.NE) goto B181;
        if (w8 == 0) goto B183;
        if ((w8 & (1UL << 0)) == 0) goto B84;

    B157:
        if (w8 == 0) goto B85;

    B77:
        if (x8 != 0) goto B86;
        goto B127;

    B159:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #2
        if (ArmCondition.NE) goto B181;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B79;
        if (x20 == 0) goto B127;
        if (x8 == 0) goto B167;
        // cmp w12, w11
        if (ArmCondition.HS) goto B110;

    B167:
        goto B194;

    B4:
        if (x19 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.MoveCommand>(/* … */);
        goto B65;

    B6:
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.NE) goto B81;
        if (x20 == 0) goto B127;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B112;

    B12:
        goto B196;

    B168:
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B127;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B43;
        if (x21 == 0) goto B127;

    B61:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;
        UnresolvedCall();
        CallConstructor<CustomProfile.ChangeLayerCommand>(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand(/* … */);
        goto B43;

    B176:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DestroyContentInCard(/* … */);
        goto B43;

    B13:
        if (x19 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.RotationCommand>(/* … */);
        goto B65;

    B31:
        if (x8 == 0) goto B127;
        if (x0 == 0) goto B127;
        _ = CustomProfile.ProfileContentViewBase.Layer;

    B34:
        if (ArmCondition.MI) goto B179;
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

    B179:
        // cmp w25, #4
        if (ArmCondition.LO) goto B43;
        // cmp w20, #0xa
        if (ArmCondition.NE) goto B181;

    B43:
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateHierarchy(/* … */);

    B181:
        return;

    B63:
        if (x19 == 0) goto B127;
        UnresolvedCall();
        CallConstructor<CustomProfile.InverseCommand>(/* … */);

    B65:

    B66:

    B182:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ExecuteControlCommand);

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

    B183:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B157;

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
        if (w0 == 0) goto B181;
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
        if (w8 != 0) goto B184;
        UnresolvedCall();

    B184:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpneMaxPlaceContentCountDialog);

    B107:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B127;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateContentToCard);

    B110:
        // cmp x10, x9

    B194:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B127;
        _ = CustomProfile.TextContentView.FontSize;
        goto B182;

    B112:
        // cmp x10, x9

    B196:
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
        if (w0 == 0) goto B181;
        if (x8 == 0) goto B127;
        // cmp w8, #1
        if (ArmCondition.LT) goto B124;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B127;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B127;
        CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateContentToCard(/* … */);
        goto B181;

    B124:
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        CustomProfile.CustomProfileUtility.OpenCollectionUseLimitDialog(/* … */);
        goto B181;

    B127:
        UnresolvedCall();
    }

    public ProfileContentViewBase GetPlacedContentInCardOf(int index)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf);

    B5:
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
        if (ArmCondition.HS) goto B28;
        _ = UnityEngine.Touch.position;
        if (x21 == 0) goto B22;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B22;
        // cmp x22, x9
        if (ArmCondition.LO) goto B5;
        goto B28;

    B14:

    B15:
        if (x8 == 0) goto B22;
        // cmp x23, x9
        if (ArmCondition.HS) goto B28;
        _ = UnityEngine.Touch.position;
        if (x21 == 0) goto B22;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetRaycastHitAllContent(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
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
        if (ArmCondition.HS) goto B28;
        _ = UnityEngine.Touch.fingerId;
        UnresolvedCall();

    B28:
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
        if (w8 == 0) goto B19;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        // fcmp s0, s8
        if (ArmCondition.LE) goto B13;

    B5:
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        // fcmp s0, s8
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.GT) goto B5;

    B13:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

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

    B22:
        // fcmp s8, s1
        if (ArmCondition.GT) goto B22;

    B5:
        if (w8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B6:
        if (w8 == 0) goto B30;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B27;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        if (w8 == 0) goto B19;

    B26:
        UnresolvedCall();
        // fcmp s0, s3
        // fcmp s2, s0
        return Result();

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B19:
        UnresolvedCall();
        goto B26;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B30:
        UnresolvedCall();
        goto B24;
    }

    public void OnEnter()
    {
        // Generated implementations: 5, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B99;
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

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B108;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B108;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B108;
        if (w9 == 0) goto B134;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B134:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x8 == 0) goto B108;
        CustomProfile.EditContentState.UpdateFrameViewLayout(/* … */);

    B17:
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B26;

    B105:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        if (x11 == 0) goto B108;
        if (x0 == 0) goto B108;
        CustomProfile.FrameViewController.SetForceButtonScale(/* … */);
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = CustomProfile.ProfileContentViewBase.IsSelectable;
        if (x20 == 0) goto B108;
        CustomProfile.EditTargetUtilityButtonGroup.SetForceShowStatus(/* … */);
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.MultiInputState>(/* … */);
        if (x21 == 0) goto B108;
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
        if (x0 == 0) goto B108;
        // cmp w24, w8
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B108;
        // cmp x24, x9
        if (ArmCondition.HS) goto B86;
        if (x27 == 0) goto B108;
        // cmp x24, x9
        if (ArmCondition.HS) goto B86;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B41;

    B48:
        CustomProfile.EditContentState.UpdateValidateFingers(/* … */);
        if (x8 == 0) goto B108;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        if (x8 == 0) goto B108;

    B52:
        // cmp x24, x10
        if (ArmCondition.GE) goto B58;
        // cmp x24, x10
        if (ArmCondition.GE) goto B58;
        if (x10 == 0) goto B108;
        // cmp x24, x11
        if (ArmCondition.HS) goto B86;
        UnresolvedCall();
        if (x8 != 0) goto B52;

    B108:
        UnresolvedCall();

    B58:
        if (x8 == 0) goto B108;
        // cmp w8, #2
        if (ArmCondition.GE) goto B66;
        if (x0 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 != 0) goto B137;
        goto B108;

    B63:
        if (x0 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 != 0) goto B137;
        goto B108;

    B66:
        if (x0 == 0) goto B108;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 == 0) goto B108;

    B137:
        if (x0 == 0) goto B108;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerUp;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B108;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerDown;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B108;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerFront;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B108;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerBack;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B108;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B108;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B108;
        UnresolvedCall();
        CustomProfile.EditContentState.UpdateSubEditUIPosition(/* … */);
        return;

    B86:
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
        if (x0 == 0) goto B53;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerBack;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerFront;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerDown;
        if (x0 == 0) goto B53;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = CustomProfile.EditTargetUtilityButtonGroup.OnSelectedLayerUp;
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

    B53:
        UnresolvedCall();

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
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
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
        if (ArmCondition.LT) goto B60;
        System.Array.Clear(/* … */);
        goto B60;

    B49:

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        return;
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
        if (x8 == 0) goto B80;

    B4:
        // cmp x21, x10
        // ccmp x21, x11, #0, lt
        if (ArmCondition.GE) goto B9;
        if (x10 == 0) goto B80;
        // cmp x21, x11
        if (ArmCondition.HS) goto B78;
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B80:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B80;
        // cmp w23, w8
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B80;
        // cmp x21, x9
        if (ArmCondition.HS) goto B78;
        if (x24 == 0) goto B80;
        // cmp x21, x9
        if (ArmCondition.HS) goto B78;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B14;

    B21:
        CustomProfile.EditContentState.UpdateValidateFingers(/* … */);
        if (x0 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x0 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B80;

    B26:
        // cmp w8, #1
        if (ArmCondition.LE) goto B30;
        if (x0 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B40;
        if (x0 == 0) goto B80;

    B30:
        // cmp w8, #1
        if (ArmCondition.GE) goto B70;
        if (x0 == 0) goto B80;
        goto B63;

    B33:
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B80;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B37:
        _ = UnityEngine.Touch.fingerId;
        // cmp w0, w25
        if (ArmCondition.EQ) goto B58;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B37;

    B39:
        goto B84;

    B40:
        if (x0 == 0) goto B80;
        goto B44;

    B42:

    B43:
        _ = UnityEngine.Touch.phase;
        // cmp w0, #0
        if (x0 == 0) goto B80;

    B44:
        // cmp w20, w8
        if (ArmCondition.GE) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B80;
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
        if (ArmCondition.HS) goto B78;
        goto B43;

    B53:
        if ((w24 & (1UL << 0)) == 0) goto B56;
        if (x0 == 0) goto B80;
        goto B68;

    B56:
        if (x0 == 0) goto B80;
        goto B63;

    B58:
        // cmp w24, w8
        if (ArmCondition.HS) goto B78;

    B84:
        _ = UnityEngine.Touch.phase;
        if (w8 == 0) goto B66;
        if (x0 == 0) goto B80;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B70;
        if (x0 == 0) goto B80;
        goto B69;

    B66:
        if (x0 == 0) goto B80;

    B68:

    B69:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B70:
        if (x8 == 0) goto B80;
        if (w8 == 0) goto B74;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B75;
        goto B77;

    B74:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B77;

    B75:
        if (x0 == 0) goto B80;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Update(/* … */);

    B77:
        CustomProfile.EditContentState.UpdateSubEditUIPosition(/* … */);
        return;

    B78:
        UnresolvedCall();
    }

    public void ScreenPointToLocalPointInContent(Vector2 inputScreenPoint, out Vector2 localPoint)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        _ = ScreenManager.RenderCamera;
        if (x0 == 0) goto B8;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRectTransform;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle);

    B8:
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
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B3:
        if (w8 == 0) goto B26;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B23;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        // fcmp s0, s3
        TailCall(UnityEngine.Quaternion.Internal_FromEulerRad);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        goto B21;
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
        _ = CustomProfile.TextContentView.FontSize;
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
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
        if (x0 == 0) goto B221;
        // cmp w8, #5
        if (ArmCondition.LT) goto B220;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B221;

    B220:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B221;

    B9:
        // cmp w20, w23
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B9;

    B221:
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B221;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.UseSnaoControl;
        if (w0 == 0) goto B233;
        CustomProfile.EditContentState.CanSnapMove(/* … */);
        if (w0 == 0) goto B233;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B221;
        goto B31;

    B30:
        if (x0 == 0) goto B221;

    B31:
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.PlacedContentCount;
        // cmp w0, #2
        if (ArmCondition.LT) goto B239;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.PlacedContentCount;
        // cmp w23, w0
        if (ArmCondition.GE) goto B239;
        if (x0 == 0) goto B221;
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
        if (x24 == 0) goto B221;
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
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (w9 != 0) goto B223;
        UnresolvedCall();

    B223:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x24 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B225;
        UnresolvedCall();

    B225:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B228;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B229;

    B227:
        // fcmp s15, s0
        // fcmp s2, s1
        // fcmp s12, s0
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) == 0) goto B230;
        goto B61;

    B228:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 != 0) goto B227;

    B229:
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B230:
        UnresolvedCall();

    B61:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B63;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B63:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B30;
        goto B30;

    B233:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B221;

    B236:
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);

    B28:
        return;

    B239:
        if ((w21 & (1UL << 0)) == 0) goto B243;
        if ((w20 & (1UL << 0)) != 0) goto B242;
        if ((w20 & (1UL << 0)) == 0) goto B250;

    B242:
        if ((w21 & (1UL << 0)) != 0) goto B255;
        goto B256;

    B243:
        if ((w8 & (1UL << 0)) != 0) goto B245;
        UnresolvedCall();

    B245:
        // tst w21, #0xff
        if (ArmCondition.NE) goto B247;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B247:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B249;
        // fcmp s15, s0
        // fcmp s2, s1
        // fcmp s12, s0
        // fcmp s0, s1

    B249:
        if ((w20 & (1UL << 0)) != 0) goto B242;

    B250:
        if ((w8 & (1UL << 0)) != 0) goto B251;
        UnresolvedCall();

    B251:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B253;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B253:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B254;

    B254:
        if ((w21 & (1UL << 0)) == 0) goto B256;

    B255:
        if ((w20 & (1UL << 0)) != 0) goto B110;

    B256:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.IgnoreInverseScale;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRect;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.ProfileCardRect;
        if ((w21 & (1UL << 0)) != 0) goto B265;
        // tst w21, #0xff
        if (ArmCondition.NE) goto B262;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B262:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B264;
        // fcmp s15, s0
        // fcmp s12, s0

    B264:

    B265:
        if ((w21 & (1UL << 0)) == 0) goto B267;
        if ((w20 & (1UL << 0)) != 0) goto B104;
        goto B272;

    B267:
        // tst w21, #0xff
        if (ArmCondition.EQ) goto B270;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 != 0) goto B271;

    B269:
        if ((w20 & (1UL << 0)) == 0) goto B272;

    B104:
        if ((w20 & (1UL << 0)) == 0) goto B276;
        goto B110;

    B270:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B269;

    B271:
        // fcmp s15, s0
        // fcmp s12, s0
        if ((w20 & (1UL << 0)) != 0) goto B104;

    B272:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B274;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B274:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B275;

    B275:
        if ((w20 & (1UL << 0)) != 0) goto B110;

    B276:
        // tst w20, #0xff
        if (ArmCondition.NE) goto B278;
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        // cmp w0, #0

    B278:
        CustomProfile.EditContentState.IsSnapMoveCandidate(/* … */);
        if (w0 == 0) goto B108;

    B108:

    B110:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        // cmp w0, w20, uxtb
        if (ArmCondition.NE) goto B129;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        // cmp w0, w21, uxtb
        if (ArmCondition.NE) goto B129;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if ((w0 & (1UL << 0)) != 0) goto B122;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if (w0 == 0) goto B163;

    B122:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if (w0 == 0) goto B162;
        if (w8 == 0) goto B309;
        if ((w8 & (1UL << 0)) == 0) goto B310;

    B281:
        if (w9 == 0) goto B311;

    B282:
        if ((w8 & (1UL << 0)) == 0) goto B312;

    B283:
        if (w8 == 0) goto B313;

    B284:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B175;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        goto B188;

    B129:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveVerticalLine(/* … */);
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if ((w0 & (1UL << 0)) != 0) goto B139;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if (w0 == 0) goto B295;

    B139:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        // cmp w0, w20, uxtb
        if (ArmCondition.EQ) goto B143;

    B143:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        // cmp w0, w21, uxtb
        if (ArmCondition.EQ) goto B147;

    B147:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B155;

    B294:
        if ((w20 & (1UL << 0)) == 0) goto B28;
        goto B159;

    B295:
        if ((w8 & (1UL << 0)) != 0) goto B296;
        UnresolvedCall();

    B296:
        if ((w21 & (1UL << 0)) == 0) goto B294;

    B155:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.UpdateVericalLine(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B28;

    B159:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.UpdateHorizontalLine(/* … */);
        goto B28;

    B162:
        goto B191;

    B163:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 != 0) goto B236;
        goto B221;

    B175:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if ((w0 & (1UL << 0)) != 0) goto B188;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);

    B188:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.UpdateVericalLine(/* … */);

    B191:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapHorizontalLine;
        if (w0 == 0) goto B307;
        if (w8 == 0) goto B314;
        if ((w8 & (1UL << 0)) == 0) goto B315;

    B302:
        if (w9 == 0) goto B316;

    B303:
        if ((w8 & (1UL << 0)) == 0) goto B317;

    B304:
        if (w8 == 0) goto B318;

    B205:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B212;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        CustomProfile.ProfileCardWorkSpaceView.SetActiveHorizontalLine(/* … */);
        goto B159;

    B307:
        goto B28;

    B212:
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapVerticalLine;
        if ((w0 & (1UL << 0)) != 0) goto B159;
        if (x8 == 0) goto B221;
        if (x0 == 0) goto B221;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B221;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B159;

    B309:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B281;

    B310:
        UnresolvedCall();
        if (w9 != 0) goto B282;

    B311:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B283;

    B312:
        UnresolvedCall();
        if (w8 != 0) goto B284;

    B313:
        UnresolvedCall();
        goto B284;

    B314:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B302;

    B315:
        UnresolvedCall();
        if (w9 != 0) goto B303;

    B316:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B304;

    B317:
        UnresolvedCall();
        if (w8 != 0) goto B205;

    B318:
        UnresolvedCall();
        goto B205;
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
        if (x0 == 0) goto B61;
        // cmp w8, #5
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B61;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B9:
        // cmp w21, w24
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B9;

    B61:
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B61;
        _ = CustomProfile.ScreenLayerCustomProfileCardEditor.UseSnaoControl;
        if (w0 == 0) goto B30;
        CustomProfile.EditContentState.CanSnapRotation(/* … */);
        if (w0 == 0) goto B30;
        if (x19 == 0) goto B61;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        CustomProfile.EditContentState.IsSnappingRotation(/* … */);
        if (w0 == 0) goto B37;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapRotationLine;
        if ((w0 & (1UL << 0)) != 0) goto B25;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.rotation;
        CustomProfile.EditContentState.SnapedRotation(/* … */);
        if (x21 == 0) goto B61;
        UnityEngine.Transform.set_rotation(/* … */);

    B25:
        if (x8 == 0) goto B61;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.localPosition;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.rotation;
        if (x21 == 0) goto B61;
        CustomProfile.ProfileCardWorkSpaceView.EnableRotationLine(/* … */);
        goto B45;

    B30:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        if (x19 == 0) goto B61;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;

    B35:
        UnityEngine.Transform.Rotate(/* … */);

    B36:
        CustomProfile.EditContentState.UpdateScreenEditParametersIfActive(/* … */);
        return;

    B37:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapRotationLine;
        if (w0 == 0) goto B41;
        goto B45;

    B41:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;
        UnityEngine.Transform.Rotate(/* … */);

    B45:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = CustomProfile.ProfileCardWorkSpaceView.IsActiveSnapRotationLine;
        if (w0 == 0) goto B36;
        if (w8 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B50:
        if (w8 == 0) goto B55;

    B51:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B36;
        goto B56;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B55:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B36;

    B56:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        CustomProfile.ProfileCardWorkSpaceView.DisableRotationLine(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B61;
        goto B35;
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
        if (w8 == 0) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B45;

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
        _ = CustomProfile.TextContentView.FontSize;
        if (w8 == 0) goto B93;
        if ((w8 & (1UL << 0)) == 0) goto B94;

    B19:
        if (w8 == 0) goto B95;

    B76:
        if ((w8 & (1UL << 0)) == 0) goto B96;

    B77:
        if (w8 == 0) goto B97;

    B78:
        if ((w8 & (1UL << 0)) == 0) goto B98;

    B79:
        if (w8 == 0) goto B99;

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        // fcmp s8, #0.0
        if ((w8 & (1UL << 0)) == 0) goto B53;
        if (w8 == 0) goto B91;

    B85:
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B86:
        if (w8 == 0) goto B64;

    B87:
        // fcmp s0, s1
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) == 0) goto B65;
        if (w8 == 0) goto B92;

    B88:
        if ((w8 & (1UL << 0)) == 0) goto B67;

    B34:
        if (w8 == 0) goto B68;

    B110:
        // fcmp s8, #0.0
        CustomProfile.TextContentView.set_FontSize(/* … */);
        goto B111;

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

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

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

    B111:
        TailCall(Sekai.CustomProfile.EditContentState.UpdateScreenEditParametersIfActive);

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B85;

    B91:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B86;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B87;

    B64:
        UnresolvedCall();
        goto B87;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B88;

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B110;

    B68:
        UnresolvedCall();
        goto B110;

    B93:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B94:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B95:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B77;

    B96:
        UnresolvedCall();
        if (w8 != 0) goto B78;

    B97:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B79;

    B98:
        UnresolvedCall();
        if (w8 != 0) goto B80;

    B99:
        UnresolvedCall();
        goto B80;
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateSelectContentStatus);

    B5:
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

    B58:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;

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
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;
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
        if (ArmCondition.GE) goto B71;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        CustomProfile.EditTargetUtilityButtonGroup.ChangePlaceType(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        goto B69;

    B41:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        CustomProfile.EditTargetUtilityButtonGroup.ChangePlaceType(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B81;
        goto B80;

    B71:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        CustomProfile.EditTargetUtilityButtonGroup.ChangePlaceType(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.localPosition;
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();

    B85:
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
        if (x21 == 0) goto B27;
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
        if (x20 == 0) goto B28;
        goto B12;

    B25:
        UnresolvedCall();

    B11:
        // cmp x22, x8
        if (ArmCondition.GE) goto B19;

    B12:
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B23;
        _ = UnityEngine.Touch.fingerId;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B27;
        // cmp x22, x9
        if (ArmCondition.HS) goto B23;
        _ = UnityEngine.Touch.fingerId;
        if (x21 != 0) goto B25;

    B27:
        UnresolvedCall();

    B19:
        return;

    B28:
        if (x8 == 0) goto B27;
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
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ProfileContentViewBase get_EditTarget()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public FrameViewController get_FrameViewController()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.get_PlacedContentCount);

    B5:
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
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.get_UseSnaoControl);

    B5:
        UnresolvedCall();
    }

    public List<int> get_ValidateFingers()
    {
        return Result();
    }

    public ProfileCardWorkSpaceView get_WorkSpaceView()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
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

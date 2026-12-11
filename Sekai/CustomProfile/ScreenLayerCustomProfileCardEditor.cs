// Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileCardEditor
{
    public ScreenLayerCustomProfileCardEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ApplyToCard(ProfileContentViewBase content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ApplyToCard);
    }

    public void ApplyToCard(ProfileContentViewBase content, Vector3 position, Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x19 == 0) goto B29;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x21 == 0) goto B29;
        UnityEngine.Transform.SetParent(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x8 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B29;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.RectTransform.rect;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        // fcmp s8, s10
        if (ArmCondition.MI) goto B35;
        // fcmp s9, s11
        if (ArmCondition.MI) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B29;
        goto B54;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B29;
        // fcmp s1, s2

    B54:
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.CreateCommand>(/* … */);
        if (x0 == 0) goto B29;
        CustomProfile.EditCommandController.Execute(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CustomProfile.ScreenLayerCustomProfileCardEditor.SelectEditTarget(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnChangePlaceStatus(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B67;
        if (x0 == 0) goto B29;
        CustomProfile.ContentHierarchyView.AddContentToFront(/* … */);
        if (x0 == 0) goto B29;
        CustomProfile.ContentHierarchyView.SelectTo(/* … */);

    B67:
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        TailJumpIndirect(x3);

    B29:
        UnresolvedCall();
    }

    public ProfileCardData BuildCardData()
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
        if (x0 == 0) goto B84;
        CustomProfile.ProfileCardView.SortContents(/* … */);
        if (w8 == 0) goto B115;
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B86:
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B155;
        UnresolvedCall();

    B155:
        // cmp w8, #0
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B84;
        goto B158;

    B9:

    B157:
        if (x25 == 0) goto B84;

    B158:
        if ((w8 & (1UL << 0)) != 0) goto B160;
        UnresolvedCall();

    B160:
        if (x8 == 0) goto B84;
        // cmp w24, w8
        if (ArmCondition.GE) goto B183;
        if (x25 == 0) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B84;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        // cmp w20, #1
        if (ArmCondition.LT) goto B122;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B84;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B84;
        UnityEngine.Transform.SetSiblingIndex(/* … */);

    B122:
        CallIndirect(x9);
        // cmp w8, #0xd
        if (ArmCondition.HI) goto B157;
        TailJumpIndirect(x9);
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B61;
        goto B50;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B49;
        goto B173;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B141;
        goto B62;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B142;
        goto B175;
        UnresolvedCall();
        CallConstructor<CustomProfile.CollectionData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B52;
        goto B53;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B55;
        goto B56;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B58;
        goto B145;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B64;
        goto B177;
        // cmp w11, w10
        if (ArmCondition.LO) goto B84;
        // cmp x9, x8
        if (ArmCondition.NE) goto B84;
        if (x25 == 0) goto B84;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B77;

    B37:
        UnresolvedCall();
        CallConstructor<CustomProfile.HonorData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B67;
        goto B179;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B148;
        goto B149;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B70;
        goto B59;
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.HS) goto B73;
        goto B151;

    B49:
        // cmp x9, x8

    B173:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 != 0) goto B181;
        goto B84;

    B141:
        // cmp x9, x8

    B62:
        CallConstructor<CustomProfile.CardData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;

    B142:
        // cmp x9, x8

    B175:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 != 0) goto B181;
        goto B84;

    B52:
        // cmp x9, x8

    B53:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 != 0) goto B181;
        goto B84;

    B55:
        // cmp x9, x8

    B56:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 != 0) goto B181;
        goto B84;

    B58:
        // cmp x9, x8

    B145:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 != 0) goto B181;
        goto B84;

    B61:
        // cmp x9, x8

    B50:
        CallConstructor<CustomProfile.GeneralData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;

    B64:
        // cmp x9, x8

    B177:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 != 0) goto B181;
        goto B84;

    B67:
        // cmp x9, x8

    B179:
        CallConstructor<CustomProfile.IconShapeData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;

    B148:
        // cmp x9, x8

    B149:
        CallConstructor<CustomProfile.TextData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;

    B70:
        // cmp x9, x8

    B59:
        CallConstructor<CustomProfile.ImageData>(/* … */);
        if (x0 == 0) goto B84;

    B181:

    B182:
        UnresolvedCall();
        goto B157;

    B73:
        // cmp x9, x8

    B151:
        CallConstructor<CustomProfile.ShapeData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;

    B76:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B37;

    B77:
        UnresolvedCall();
        CallConstructor<CustomProfile.BondsHonorData>(/* … */);
        if (x0 == 0) goto B84;
        goto B182;

    B183:
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardData>(/* … */);
        return Result();

    B115:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B86;
        goto B5;

    B84:
        UnresolvedCall();
    }

    public void ChangeStateTo(CardEditorStateType to)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void CompletedSaveNotice(ref Texture2D texture, ProfileCardData newCardData)
    {
        if (x22 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = TweenBase.IsActive;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B6;
        _ = TweenBase.IsActive;
        if (w0 == 0) goto B4;

    B11:
        if (x22 == 0) goto B6;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        CustomProfile.SaveNoticeView.Play(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public TextureFromUIFactory CreateImageFactory(Vector2 generateImageSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w9 == 0) goto B23;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B21:
        if (w8 == 0) goto B24;

    B11:
        if (x19 == 0) goto B15;

    B12:
        // fcmp s0, s2
        // fcmp s1, s2
        UI.TextureFromUIFactory.Setup(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if (w9 != 0) goto B20;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B24:
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B15:
        UnresolvedCall();
    }

    private void CreateSelectorSubWindow(ContentCategoryType type)
    {
        // Generated implementations: 1, 12 bytes total.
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
        CustomProfile.CustomProfileUtility.CreateSelectorSubWindow(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        // cmp w20, #3
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CustomProfile.CustomProfileSelectMemberSubWindow.SetupFilterSortData(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void DeselectCategoryButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.EditCategoryList.AllDeselect);

    B5:
        UnresolvedCall();
    }

    public void DeselectEditTarget()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B5;
        CustomProfile.ContentHierarchyView.DeselectAll(/* … */);

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void DestroyContentInCard(IContentAccesable content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CustomProfile.DestroyCommand>(/* … */);
        if (x0 == 0) goto B4;
        CustomProfile.EditCommandController.Execute(/* … */);
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus);

    B4:
        UnresolvedCall();
    }

    public void DestroyImageFactory(ref TextureFromUIFactory imageFactory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UI.TextureFromUIFactory.Release(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B10;
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B7:
        UnresolvedCall();
    }

    private UniTask DisposeCardViewAnimations()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x28 == 0) goto B20;
        if (x0 == 0) goto B21;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B20;
        // cmp x21, x8
        if (ArmCondition.GE) goto B25;
        if (x28 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();
        if (x28 != 0) goto B9;

    B20:
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.GE) goto B29;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Cysharp.Threading.Tasks.UniTask.WhenAll(/* … */);
        return Result();

    B28:
        UnresolvedCall();

    B29:
        if (x19 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        UnresolvedCall();
    }

    private ProfileContentViewBase DuplicateContent(IContentAccesable source)
    {
        // Generated implementations: 2, 96 bytes total.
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

    B2:
        if (x19 == 0) goto B77;
        if (x9 == 0) goto B78;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B5;

    B78:
        UnresolvedCall();
        goto B99;

    B79:

    B99:
        CallIndirect(x8);
        // cmp w8, #9
        if (ArmCondition.LE) goto B106;
        // cmp w8, #0xb
        if (ArmCondition.LE) goto B87;
        // cmp w8, #0xc
        if (ArmCondition.EQ) goto B158;
        // cmp w8, #0xd
        if (ArmCondition.EQ) goto B159;
        // cmp w8, #0xe
        if (ArmCondition.NE) goto B46;
        // cmp w11, w10
        if (ArmCondition.LO) goto B97;
        // cmp x9, x8
        if (ArmCondition.NE) goto B97;
        _ = CustomProfile.IconShapeContentView.MainAlpha;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateIconShapeData>(/* … */);
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateIconShapeContent);

    B106:
        // cmp w8, #7
        if (ArmCondition.GT) goto B111;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B92;
        // cmp w8, #7
        if (ArmCondition.NE) goto B46;
        // cmp w11, w10
        if (ArmCondition.LO) goto B97;
        // cmp x9, x8
        if (ArmCondition.NE) goto B97;
        _ = CustomProfile.TextContentView.Value;
        _ = CustomProfile.TextContentView.FontId;
        _ = CustomProfile.TextContentView.Align;
        _ = CustomProfile.TextContentView.FontSize;
        _ = CustomProfile.TextContentView.OutlineSize;
        _ = CustomProfile.TextContentView.FontColorId;
        _ = CustomProfile.TextContentView.OutlineColorId;
        _ = CustomProfile.TextContentView.LineSpacing;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateTextData>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateTextContent);

    B111:
        // cmp w8, #8
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #9
        if (ArmCondition.NE) goto B46;
        // cmp w11, w10
        if (ArmCondition.LO) goto B97;
        // cmp x9, x8
        if (ArmCondition.NE) goto B97;
        _ = CustomProfile.ColorShapeContentViewBase.MainAlpha;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineAlpha;
        _ = CustomProfile.ColorShapeContentViewBase.OutlineSize;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateShapeData>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateShapeContent);

    B87:
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #0xb
        if (ArmCondition.NE) goto B46;
        // cmp w11, w10
        if (ArmCondition.LO) goto B97;
        // cmp x9, x8
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateStampData>(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateStampContent);

    B92:
        // cmp w11, w10
        if (ArmCondition.LO) goto B97;
        // cmp x9, x8
        if (ArmCondition.NE) goto B97;
        if (x21 == 0) goto B77;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B55;

    B19:
        // cmp w11, w10
        if (ArmCondition.LO) goto B97;
        // cmp x9, x8
        if (ArmCondition.NE) goto B97;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B97;
        if (x8 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateImageData>(/* … */);
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        goto B147;

    B158:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass98_0>(/* … */);
        if (x20 == 0) goto B77;
        // cmp w11, w9
        if (ArmCondition.HS) goto B130;
        // cmp w11, w9
        if (ArmCondition.LO) goto B131;

    B123:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B132;
        goto B97;

    B37:
        // cmp w9, w11
        if (ArmCondition.LO) goto B39;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B148;

    B39:
        // cmp w9, w11
        if (ArmCondition.LO) goto B97;
        // cmp x8, x10
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateCollectionData>(/* … */);
        goto B149;

    B159:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass98_1>(/* … */);
        if (x20 == 0) goto B77;
        // cmp w11, w9
        if (ArmCondition.HS) goto B138;
        // cmp w11, w9
        if (ArmCondition.LO) goto B139;

    B129:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B140;
        goto B97;

    B130:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B123;

    B131:
        UnresolvedCall();
        if (x8 == 0) goto B97;

    B132:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        _ = MasterDataManager.CustomProfileCharacterIconResources;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B97;
        if (w8 != 0) goto B137;
        UnresolvedCall();

    B137:
        CustomProfile.CustomProfileUtility.BuildIconViewName(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateImageData>(/* … */);
        goto B146;

    B138:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B129;

    B139:
        UnresolvedCall();
        if (x8 == 0) goto B97;

    B140:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        _ = MasterDataManager.CustomProfileMaterialResources;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B97;
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        CustomProfile.CustomProfileUtility.BuildIconViewName(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateImageData>(/* … */);

    B146:

    B147:
        CustomProfile.CustomProfileUtility.InstantiateImageContent(/* … */);
        goto B46;

    B148:
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateCollectionData>(/* … */);

    B149:
        if (x19 == 0) goto B97;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateCollectionContent);

    B54:

    B55:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B62;
        _ = CustomProfile.HonorContentView.DataId;
        if (x20 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B97;
        _ = CustomProfile.HonorContentView.DataId;
        if (x8 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateHonorData>(/* … */);
        goto B153;

    B62:
        _ = CustomProfile.HonorContentView.DataId;
        if (x20 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B97;
        if (x24 == 0) goto B77;
        // cmp w11, w10
        if (ArmCondition.LO) goto B77;
        // cmp x9, x8
        if (ArmCondition.NE) goto B77;
        // cmp w8, #4
        if (ArmCondition.NE) goto B69;
        goto B71;

    B97:

    B46:
        return Result();

    B69:
        // cmp w8, #2
        // cmp w8, #1
        if (ArmCondition.NE) goto B71;
        goto B72;

    B71:
        // cmp w8, #2

    B72:
        _ = CustomProfile.HonorContentView.DataId;
        if (x8 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateHonorData>(/* … */);

    B153:
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        CustomProfile.CustomProfileUtility.InstantiateHonorContent(/* … */);
        goto B46;

    B77:
        UnresolvedCall();
    }

    public void DuplicateContentToCard(ProfileContentViewBase source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateContent(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B4:
        if (x20 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x22 == 0) goto B38;
        UnityEngine.Transform.SetParent(/* … */);
        if (x21 == 0) goto B38;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.localScale;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B38;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B38;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B38;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x21 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B38;
        UnresolvedCall();
        CustomProfile.ScreenLayerCustomProfileCardEditor.SelectEditTarget(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnChangePlaceStatus(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B38;
        CustomProfile.ContentHierarchyView.AddContentToFront(/* … */);
        if (x0 == 0) goto B38;
        CustomProfile.ContentHierarchyView.SelectTo(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<CustomProfile.DuplicateCommand>(/* … */);
        if (x0 == 0) goto B38;
        CustomProfile.EditCommandController.Execute(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        TailJumpIndirect(x3);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B25:
        if (x21 == 0) goto B38;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B28:
        if (w8 == 0) goto B36;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B38:
        UnresolvedCall();
    }

    public ProfileCardView DuplicateProfileCardView(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.Instantiate<object>);
    }

    public void ExecuteControlCommand(EditCommandBase command)
    {
        if (x0 == 0) goto B2;
        CustomProfile.EditCommandController.Execute(/* … */);
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus);

    B2:
        UnresolvedCall();
    }

    public List<ProfileContentViewBase> GetAllValidateContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if (x20 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B25;
        goto B36;

    B34:
        UnresolvedCall();

    B35:
        if (x24 == 0) goto B25;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x8 == 0) goto B25;
        // cmp w21, w8
        if (ArmCondition.GE) goto B47;
        if (x24 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        goto B44;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B44:
        if (x24 == 0) goto B25;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B35;
        if (x20 != 0) goto B34;

    B25:
        UnresolvedCall();

    B47:
        return Result();
    }

    public List<ProfileContentViewBase> GetContentsTypeOf(ContentType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x21 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B18;
        if (x21 == 0) goto B37;
        goto B28;

    B27:
        if (x24 == 0) goto B18;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B18;
        // cmp w22, w8
        if (ArmCondition.GE) goto B47;
        if (x24 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B18;
        CallIndirect(x9);
        // cmp w0, w19
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        goto B27;

    B37:

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x8 == 0) goto B18;
        // cmp w22, w8
        if (ArmCondition.GE) goto B47;
        if (x24 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        // cmp w0, w19
        if (ArmCondition.EQ) goto B18;
        if (x24 != 0) goto B38;

    B18:
        UnresolvedCall();

    B47:
        return Result();
    }

    public ProfileContentViewBase GetPlacedContentOf(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();

    B33:
        if (x20 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp x0, #0
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B25;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B6;

    B25:
        UnresolvedCall();
        goto B27;

    B9:
        UnresolvedCall();
        // cmp x0, #0
        if (x0 != 0) goto B28;

    B37:
        return Result();

    B11:

    B27:
        CallIndirect(x9);
        UnresolvedCall();
        // cmp x0, #0
        if (x0 == 0) goto B37;

    B28:
        if (x9 == 0) goto B29;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B29:
        UnresolvedCall();
        goto B38;

    B18:

    B38:
        CallIndirect(x9);
        return Result();

    B20:
        UnresolvedCall();
    }

    public List<ProfileContentViewBase> GetSortedAllValidContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if (x20 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B26;
        CustomProfile.ProfileCardView.SortContents(/* … */);
        if (x24 == 0) goto B26;
        goto B38;

    B36:
        UnresolvedCall();

    B37:
        if (x24 == 0) goto B26;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x8 == 0) goto B26;
        // cmp w21, w8
        if (ArmCondition.GE) goto B49;
        if (x24 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B46;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B46:
        if (x24 == 0) goto B26;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B37;
        if (x20 != 0) goto B36;

    B26:
        UnresolvedCall();

    B49:
        return Result();
    }

    private IEnumerator IntervalProcessCoroutine(Action action, Func<bool> continueCondition, float intervalTimeSec, float decreaseLoopPerSec)
    {
        // Generated implementations: 6, 484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<IntervalProcessCoroutine>d__141>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Generated implementations: 6, 912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B168;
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

    B168:
        if ((w8 & (1UL << 0)) != 0) goto B170;
        UnresolvedCall();

    B170:
        if (x0 == 0) goto B154;
        OutGameController.PlayBgm(/* … */);
        if (x0 == 0) goto B154;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x9 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B154;
        ScreenManager.ShowBackground(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = UnityEngine.EventSystems.EventSystem.current;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.PointerEventData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B154;
        DynamicAtlasStudio.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.EditCommandController>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.EditorTopState>(/* … */);
        if (x20 == 0) goto B154;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.EditContentState>(/* … */);
        if (x20 == 0) goto B154;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SelectContentState>(/* … */);
        if (x20 == 0) goto B154;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.PreviewCardState>(/* … */);
        if (x20 == 0) goto B154;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.SaveCardState>(/* … */);
        if (x20 == 0) goto B154;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 == 0) goto B24;
        if (x8 != 0) goto B181;
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.BootArgs>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardData>(/* … */);
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        goto B181;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B154;
        if (x8 == 0) goto B173;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B154;
        if (x8 == 0) goto B172;
        // cmp w12, w11
        if (ArmCondition.HS) goto B174;

    B172:
        UnresolvedCall();
        if (x8 != 0) goto B39;
        goto B175;

    B173:
        goto B224;

    B174:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B39;

    B175:

    B224:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.BootArgs>(/* … */);
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B154;
        if (x1 == 0) goto B225;
        goto B180;

    B225:
        if (w9 != 0) goto B227;
        UnresolvedCall();

    B227:
        CustomProfile.CustomProfileUtility.GetCardData(/* … */);

    B180:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B237;
        UnresolvedCall();

    B237:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<OnBootCoroutine>d__131>(/* … */);
        if (x20 == 0) goto B154;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B181:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B238:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_0>(/* … */);
        if (x8 == 0) goto B154;
        if (w8 != 0) goto B182;
        UnresolvedCall();

    B182:
        CustomProfile.CustomProfileUtility.GetAllHasResourceUserData(/* … */);
        if (x22 == 0) goto B154;
        UnresolvedCall();
        // cmp w20, #3
        if (ArmCondition.GT) goto B190;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B241;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B243;
        // cmp w20, #3
        if (ArmCondition.NE) goto B209;
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_3>(/* … */);
        if (x23 == 0) goto B154;
        UnresolvedCall();
        if (x8 == 0) goto B154;

    B57:
        if (x0 == 0) goto B154;
        // cmp w1, w8
        if (ArmCondition.GE) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B154;
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B154;
        if (x8 != 0) goto B57;
        goto B154;

    B190:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B242;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B244;
        // cmp w20, #6
        if (ArmCondition.NE) goto B209;
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_6>(/* … */);
        if (x23 == 0) goto B154;
        UnresolvedCall();
        if (x8 == 0) goto B154;

    B68:
        if (x0 == 0) goto B154;
        // cmp w1, w8
        if (ArmCondition.GE) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B154;
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B154;
        if (x8 != 0) goto B68;
        goto B154;

    B241:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_1>(/* … */);
        if (x23 == 0) goto B154;
        UnresolvedCall();
        if (x8 == 0) goto B154;

    B79:
        if (x0 == 0) goto B154;
        // cmp w1, w8
        if (ArmCondition.GE) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B154;
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B154;
        if (x8 != 0) goto B79;
        goto B154;

    B242:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_4>(/* … */);
        if (x23 == 0) goto B154;
        UnresolvedCall();
        if (x8 == 0) goto B154;

    B90:
        if (x0 == 0) goto B154;
        // cmp w1, w8
        if (ArmCondition.GE) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B154;
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B154;
        if (x8 != 0) goto B90;
        goto B154;

    B243:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_2>(/* … */);
        if (x23 == 0) goto B154;
        UnresolvedCall();
        if (x8 == 0) goto B154;

    B101:
        if (x0 == 0) goto B154;
        // cmp w1, w8
        if (ArmCondition.GE) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B154;
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B154;
        if (x8 != 0) goto B101;
        goto B154;

    B244:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass121_5>(/* … */);
        if (x23 == 0) goto B154;
        UnresolvedCall();
        if (x8 == 0) goto B154;

    B112:
        if (x0 == 0) goto B154;
        // cmp w1, w8
        if (ArmCondition.GE) goto B209;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B154;
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B154;
        if (x8 != 0) goto B112;
        goto B154;

    B209:
        if (x0 == 0) goto B154;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w20, #0xb
        if (ArmCondition.NE) goto B238;
        if (w8 != 0) goto B211;
        UnresolvedCall();

    B211:
        CustomProfile.CustomProfileUtility.GetAllOtherMasterData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B154;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B154;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B127:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B136;
        if ((w9 & (1UL << 0)) != 0) goto B214;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B132;
        goto B133;

    B214:
        if ((w9 & (1UL << 0)) != 0) goto B133;

    B132:
        UnresolvedCall();

    B133:
        UnresolvedCall();
        UnresolvedCall();
        if (x2 == 0) goto B155;
        if (x0 == 0) goto B156;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B127;

    B136:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B137:
        if (w8 != 0) goto B215;
        UnresolvedCall();

    B215:
        CustomProfile.CustomProfileUtility.GetClientUserProfileData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B154;
        if (x20 == 0) goto B154;
        // cmp w9, #1
        if (ArmCondition.LT) goto B147;

    B143:
        if (x2 == 0) goto B154;
        if (x0 == 0) goto B154;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B143;
        if (x8 == 0) goto B154;

    B147:
        if (x20 == 0) goto B154;
        // cmp w8, #1
        if (ArmCondition.LT) goto B153;

    B150:
        if (x2 == 0) goto B154;
        if (x0 == 0) goto B154;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B150;

    B153:
        return;

    B154:
        UnresolvedCall();

    B155:
        UnresolvedCall();
        goto B157;

    B156:
        UnresolvedCall();

    B157:
        goto B218;

    B218:
        goto B162;
        goto B162;
        goto B162;

    B162:
        // cmp w1, #1
        if (ArmCondition.NE) goto B221;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B137;
        UnresolvedCall();

    B221:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator OnBootCoroutine()
    {
        // Generated implementations: 6, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<OnBootCoroutine>d__131>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnChangePlaceStatus()
    {
        if (x25 == 0) goto B8;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B8;
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetPlacedContentOf(/* … */);
        if (x0 == 0) goto B8;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (x25 != 0) goto B11;

    B8:
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w22, #1
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B20;
        if (x0 == 0) goto B8;
        // cmp w22, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
        return;
    }

    private void OnCheckBackScreen(bool isWaitAnimation)
    {
        // Generated implementations: 1, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass136_0>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        CustomProfile.ScreenLayerCustomProfileCardEditor.BuildCardData(/* … */);
        if (w8 == 0) goto B8;
        CustomProfile.CustomProfileUtility.ExistDiffCardData(/* … */);
        if (w0 == 0) goto B9;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpenCheckBackScreenDialog);

    B8:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.ExistDiffCardData(/* … */);
        if (w0 != 0) goto B5;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B13:
        UnresolvedCall();
    }

    private void OnCheckRevertOf(bool revert)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (x0 == 0) goto B8;
        CustomProfile.EditCommandController.AllUndo(/* … */);
        if (x0 == 0) goto B8;
        CustomProfile.EditCommandController.Clear(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnChangePlaceStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateHierarchy(/* … */);
        if (x0 == 0) goto B8;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnCheckSaveImagePermission()
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass148_0>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        ScreenShotUtility.CheckPermission(/* … */);
        if (w0 == 0) goto B9;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B30;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        CustomProfile.ScreenLayerCustomProfileCardEditor.CreateImageFactory(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.ScreenShotAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        if (w8 == 0) goto B21;
        if (x19 != 0) goto B25;
        goto B22;

    B9:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialog);

    B13:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B15:
        if (w8 == 0) goto B28;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        if (x19 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B25:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionAskDialog);

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B30:
        UnresolvedCall();
    }

    private void OnCloseHierarchy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B33;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;
        goto B19;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B35:
        if (x0 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.GE) goto B19;

    B40:
        CustomProfile.ScreenLayerCustomProfileCardEditor.DeselectEditTarget(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B34;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B19:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B34;
        CustomProfile.ContentHierarchyView.Inactivate(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B13;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B11:
        if (x20 == 0) goto B15;
        ScreenLayerHeader.ShowMenuButton(/* … */);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit);

    B15:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = TweenBase.IsActive;
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B28;
        _ = TweenBase.IsActive;
        if (w0 == 0) goto B36;

    B34:
        if (x20 == 0) goto B28;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);

    B36:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B9;
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnCloseHierarchy(/* … */);

    B9:
        if (x0 == 0) goto B28;
        DynamicAtlasStudio.GetRendererInfo(/* … */);
        if (x0 == 0) goto B28;
        goto B13;

    B12:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B28;

    B13:
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B17:
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B28;
        DynamicAtlasStudio.Release(/* … */);
        if (x0 == 0) goto B28;
        CustomProfile.ProfileCardView.Clear(/* … */);
        if (x0 == 0) goto B28;
        CustomProfile.EditCommandController.Clear(/* … */);
        if (x0 == 0) goto B28;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B28;
        OutGameController.PlayBgm(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public void OnFinishLoadRenderInfo(DynamicAtlasStudio.RendererInfo info)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DynamicAtlasStudio.AddRenderInfo);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 9, 1016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B49;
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

    B49:
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x20 == 0) goto B44;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.PushBackButtonCallback(/* … */);
        if (x0 == 0) goto B44;
        CustomProfile.EditCategoryList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x20 != 0) goto B17;
        goto B44;

    B16:
        UnresolvedCall();
        if (x20 == 0) goto B44;

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 != 0) goto B57;
        goto B44;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B57:
        CustomProfile.CustomProfileMenu.Setup(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        CallIndirect(x9);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = CustomProfile.CustomProfileUtility.SnapToggleState;
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnChangePlaceStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B44;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x23 == 0) goto B44;

    B72:
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x8 == 0) goto B44;
        // cmp w20, w8
        if (ArmCondition.GE) goto B82;
        if (x23 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x23 == 0) goto B44;
        CallIndirect(x9);
        if (x23 != 0) goto B72;

    B44:
        UnresolvedCall();

    B82:
        return;

    B45:
        UnresolvedCall();
    }

    private void OnOpenHierarchy()
    {
        // Generated implementations: 9, 4136 bytes total.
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
        if (x0 == 0) goto B28;
        CustomProfile.EditCategoryList.AllDeselect(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B28;
        CustomProfile.ContentHierarchyView.Activate(/* … */);
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;
        goto B27;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B23:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B27;
        if (x19 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x8 == 0) goto B51;

    B51:
        TailCall(Sekai.CustomProfile.ContentHierarchyView.SelectTo);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void OnPostScreenShotProcess(Texture2D texture)
    {
        // Generated implementations: 3, 704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<>c__DisplayClass117_0>(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        UnityEngine.ImageConversion.EncodeToPNG(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenShotUtility.SaveToNativeGallery);

    B5:
        UnresolvedCall();
    }

    private void OnRedo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        CustomProfile.EditCommandController.Redo(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B22;
        goto B19;

    B17:
        if (x0 == 0) goto B22;

    B19:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.PlaySEOneShot(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnChangePlaceStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateHierarchy(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B11;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B11;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B11;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B11;
        _ = CustomProfile.ContentHierarchyView.RectTransform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        return;

    B18:
        TailCall(Sekai.CustomProfile.ContentHierarchyView.OnChangeSize);

    B11:
        UnresolvedCall();
    }

    private void OnSelectCategoryMenuType(ContentCategoryType type)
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

    B2:
        if (w20 == 0) goto B39;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (w8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        if (x21 != 0) goto B11;
        goto B40;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if (x21 == 0) goto B40;

    B11:
        // cmp w8, w9
        if (ArmCondition.LE) goto B17;
        // cmp w20, #5
        if (ArmCondition.NE) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        _ = MasterDataManager.CustomProfileTextColors;
        ImprovedLinq.First<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B17:
        if (x0 == 0) goto B40;
        CustomProfile.EditCategoryList.AllDeselect(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpneMaxPlaceContentCountDialog);

    B21:
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.CreateSelectorSubWindow);

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateTextData>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CustomProfile.CustomProfileUtility.InstantiateTextContent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        CustomProfile.ScreenLayerCustomProfileCardEditor.ApplyToCard(/* … */);
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B39;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B37:
        UnresolvedCall();
        if (x0 == 0) goto B40;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.SafeOpenEditParamScreen(/* … */);

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    private void OnStartSelectRevertType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpenCleanupDialog);
    }

    private void OnUndo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        CustomProfile.EditCommandController.Undo(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x0 == 0) goto B22;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B22;
        goto B19;

    B17:
        if (x0 == 0) goto B22;

    B19:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        SoundManager.PlaySEOneShot(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateUndoRedoStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.OnChangePlaceStatus(/* … */);
        CustomProfile.ScreenLayerCustomProfileCardEditor.UpdateHierarchy(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 2560 bytes, 198 blocks, 72 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.CustomProfile.CustomProfileMenu.ReleaseAllButtonEvents x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.get_SnapToggleState x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.set_SnapToggleState x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.DisposeCardViewAnimations x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.RemoveScreenEditParameterIfActive x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x5
        // Generated implementations: 2, 2572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator OverwriteBackCallBackCoroutine(bool isWaitAnimation)
    {
        // Generated implementations: 7, 668 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CustomProfile.ScreenLayerCustomProfileCardEditor.<OverwriteBackCallBackCoroutine>d__143>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void PopBackButtonCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void PushBackButtonCallback(Action<bool> callback)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void RemoveScreenEditParameterIfActive()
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
        CallIndirect(x9);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SafeOpenEditParamScreen(ProfileContentViewBase editTarget)
    {
        // Generated implementations: 2, 412 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B29;

    B4:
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B6:
        if (x20 == 0) goto B30;
        CallIndirect(x9);
        // cmp w0, #7
        if (ArmCondition.EQ) goto B9;
        CallIndirect(x9);
        // cmp w0, #9
        if (ArmCondition.EQ) goto B9;
        CallIndirect(x9);
        // cmp w0, #0xe
        if (ArmCondition.NE) goto B29;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B30;
        CustomProfile.EditCategoryList.AllDeselect(/* … */);
        CallIndirect(x9);
        // cmp w0, #0xe
        if (ArmCondition.EQ) goto B19;
        // cmp w0, #9
        if (ArmCondition.EQ) goto B17;
        // cmp w0, #7
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B30;
        goto B39;

    B17:
        if (x0 == 0) goto B30;
        goto B39;

    B19:
        if (x0 == 0) goto B30;

    B39:
        CustomProfile.EditCategoryList.Select(/* … */);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileSubWindowData>(/* … */);
        if (x21 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void SaveAndReturnTopAsync()
    {
        // Async MoveNext: 1092 bytes, 62 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.ChangeStateTo x1
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.PushBackButtonCallback x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public UniTask ScreenShotAsync(TextureFromUIFactory imageFactory, Action<Texture2D> finishCreatedTextureTask)
    {
        // Async MoveNext: 2144 bytes, 131 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CustomProfile.ProfileCardView.get_RectTransform x3
        // Async call: Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor.DuplicateProfileCardView x1
        // Async call: Sekai.UI.TextureFromUIFactory.CreateAsync x1
        // Async call: Sekai.UI.TextureFromUIFactory.get_RenderTextureSize x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.RectTransform.get_sizeDelta x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Generated implementations: 4, 2272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SelectEditTarget(ProfileContentViewBase content, bool isPlaySound, bool isSelectFromHierarchy)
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

    B2:
        if (x0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B39;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Exit(/* … */);

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (w22 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        SoundManager.PlaySEOneShot(/* … */);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B39;
        goto B20;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B39;

    B20:
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B34;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetIndexInValidContents(/* … */);
        if (w0 == 0) goto B26;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B39;
        if (x21 == 0) goto B39;
        CustomProfile.ContentHierarchyView.SelectTo(/* … */);
        goto B34;

    B26:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B28:
        if (w8 == 0) goto B37;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B39:
        UnresolvedCall();
    }

    private bool TryGetIndexInValidContents(ProfileContentViewBase targetContent, out int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;
        goto B11;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public bool TryGetRaycastHitAllContent(Vector2 screenPosition, bool enableLockAnimation, out List<ProfileContentViewBase> hitContents, out bool onlyHitEmptySpace, out bool hitMenu)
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

    B2:
        if (x8 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B88;
        UnityEngine.EventSystems.EventSystem.RaycastAll(/* … */);
        if (x24 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B104;
        goto B11;

    B9:

    B89:
        // cmp w28, w8
        if (ArmCondition.GE) goto B59;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B88;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B32;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B16:
        if (x23 == 0) goto B88;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B32;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GE) goto B90;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B90:
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        if ((w8 & (1UL << 0)) == 0) goto B93;
        if (x0 != 0) goto B101;
        goto B88;

    B92:
        if (x0 != 0) goto B101;
        goto B88;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B90;

    B32:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B36;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B36:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B40;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B40:
        if (w8 == 0) goto B43;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B89;
        goto B44;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B89;

    B44:
        if (x0 == 0) goto B88;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B89;
        if (w8 == 0) goto B54;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B89;
        goto B55;

    B93:
        if (x8 == 0) goto B88;
        // cmp w8, #0
        if (ArmCondition.LE) goto B98;
        if (x0 != 0) goto B101;
        goto B88;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B89;

    B55:
        if (x8 == 0) goto B88;
        if ((w8 & (1UL << 0)) != 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        goto B89;

    B98:
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        UnityEngine.Object.op_Equality(/* … */);
        if (x20 == 0) goto B88;

    B101:
        UnresolvedCall();
        goto B89;

    B59:
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B107;
        if (x0 == 0) goto B88;
        if (w8 == 0) goto B105;
        // cmp w8, #1
        if (ArmCondition.LT) goto B105;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B88;
        CustomProfile.ProfileCardWorkSpaceView.SafePlayLockAlphaAnimation(/* … */);
        goto B72;

    B104:

    B105:
        if ((w9 & (1UL << 0)) == 0) goto B108;
        goto B72;

    B107:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B108:
        if (w8 == 0) goto B72;
        if (x8 == 0) goto B88;

    B72:
        if (w8 == 0) goto B80;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B81;

    B74:
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;

    B75:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B88;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x8 != 0) goto B84;
        goto B88;

    B80:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B74;

    B81:
        if (x0 == 0) goto B88;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.GE) goto B75;

    B83:
        if (x8 == 0) goto B88;

    B84:
        // cmp w8, #0
        if (ArmCondition.LE) goto B87;
        if (x8 == 0) goto B88;

    B86:
        // cmp w8, #0
        return Result();

    B87:
        // cmp w8, #0
        if (x8 != 0) goto B86;

    B88:
        UnresolvedCall();
    }

    private bool TryGetValidContentFromLayer(int layer, out ProfileContentViewBase result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B15;
        if (ArmCondition.LT) goto B14;
        // cmp w20, w9
        if (w20 == 0) goto B7;
        // cmp w9, w10
        // cmp w10, #2
        if (ArmCondition.HS) goto B17;
        goto B10;

    B7:
        goto B13;

    B17:

    B9:
        if (ArmCondition.NE) goto B9;

    B10:
        // cmp w9, w10
        if (ArmCondition.EQ) goto B14;
        // cmp w20, w10
        if (ArmCondition.NE) goto B10;
        // cmp w10, w8

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.ExistsDialog(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B12:
        return;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B15:
        UnresolvedCall();
    }

    public void UpdateHierarchy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B8;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x20 == 0) goto B18;
        CustomProfile.ContentHierarchyView.UpdateView(/* … */);
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B16;

    B8:
        return;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B10:
        if (x0 == 0) goto B18;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B16;
        CustomProfile.ScreenLayerCustomProfileCardEditor.TryGetIndexInValidContents(/* … */);
        if (w0 == 0) goto B16;
        CustomProfile.ScreenLayerCustomProfileCardEditor.GetSortedAllValidContents(/* … */);
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        TailCall(Sekai.CustomProfile.ContentHierarchyView.SelectTo);

    B16:
        if (x0 == 0) goto B18;
        TailCall(Sekai.CustomProfile.ContentHierarchyView.DeselectAll);

    B18:
        UnresolvedCall();
    }

    public void UpdateSelectContentStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B14;
        CustomProfile.EditTargetUtilityButtonGroup.Show(/* … */);
        goto B12;

    B19:
        if (x0 == 0) goto B14;
        CustomProfile.EditTargetUtilityButtonGroup.Hide(/* … */);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.CustomProfile.FrameViewController.ChangeEnableStatus);

    B14:
        UnresolvedCall();
    }

    private void UpdateUndoRedoStatus()
    {
        if (x0 == 0) goto B17;
        _ = CustomProfile.EditCommandController.CanRedo;
        if (x20 == 0) goto B17;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        UI.CustomButton.HideCover(/* … */);
        goto B21;

    B20:
        UI.CustomButton.ShowCover(/* … */);

    B21:
        if (x0 == 0) goto B17;
        _ = CustomProfile.EditCommandController.CanUndo;
        if (x20 == 0) goto B17;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        UI.CustomButton.HideCover(/* … */);
        goto B25;

    B24:
        UI.CustomButton.ShowCover(/* … */);

    B25:
        if (x0 == 0) goto B17;
        _ = CustomProfile.EditCommandController.CanRedo;
        if (x20 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        _ = CustomProfile.EditCommandController.CanUndo;
        if (x19 == 0) goto B17;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B17:
        UnresolvedCall();
    }

    public ScreenLayerCustomProfileCardEditor.BootArgs get_BootData()
    {
        return Result();
    }

    public IProfileContentSelectable get_CurrentContentSelector()
    {
        return Result();
    }

    public CustomProfileSelectorSubWindowBase get_CurrentSelectorWindow()
    {
        return Result();
    }

    public DynamicAtlasStudio get_DynamicAtlasStudio()
    {
        return Result();
    }

    public EditTargetUtilityButtonGroup get_EditButtonGroup()
    {
        return Result();
    }

    public ProfileContentViewBase get_EditTarget()
    {
        return Result();
    }

    public bool get_EnableSavedNotice()
    {
        return Result();
    }

    public FrameViewController get_FrameViewController()
    {
        return Result();
    }

    public bool get_IsSaving()
    {
        return Result();
    }

    public bool get_IsSelectFromHierarchy()
    {
        return Result();
    }

    public bool get_LatestSaveResult()
    {
        return Result();
    }

    public int get_PlacedContentCount()
    {
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    public PreviewScreen get_PreviewScreen()
    {
        return Result();
    }

    public Rect get_ProfileCardRect()
    {
        if (x0 == 0) goto B3;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.get_rect);

    B3:
        UnresolvedCall();
    }

    public RectTransform get_ProfileCardRectTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.ProfileCardView.get_RectTransform);

    B5:
        UnresolvedCall();
    }

    public bool get_UseSnaoControl()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #2
        return Result();

    B5:
        UnresolvedCall();
    }

    public Dictionary<ResourceType, List<UserCustomProfileResource>> get_UserResourceTable()
    {
        return Result();
    }

    public ProfileCardWorkSpaceView get_WorkSpaceView()
    {
        return Result();
    }

    private void set_BootData(ScreenLayerCustomProfileCardEditor.BootArgs value)
    {
        TailCall(Unresolved);
    }

    public void set_CurrentContentSelector(IProfileContentSelectable value)
    {
        TailCall(Unresolved);
    }

    public void set_CurrentSelectorWindow(CustomProfileSelectorSubWindowBase value)
    {
        TailCall(Unresolved);
    }

    private void set_EditTarget(ProfileContentViewBase value)
    {
        TailCall(Unresolved);
    }

    private void set_EnableSavedNotice(bool value)
    {
        return;
    }

    public void set_IsSaving(bool value)
    {
        return;
    }

    public void set_IsSelectFromHierarchy(bool value)
    {
        return;
    }

    public void set_LatestSaveResult(bool value)
    {
        return;
    }

    private void set_UserResourceTable(Dictionary<ResourceType, List<UserCustomProfileResource>> value)
    {
        TailCall(Unresolved);
    }

}

// Sekai.PlayListWorldCell
namespace Sekai;

class PlayListWorldCell
{
    public PlayListWorldCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdjustBalloonHeight(float y)
    {
        if (x19 == 0) goto B2;
        _ = UnityEngine.Transform.localPosition;
        TailCall(UnityEngine.Transform.set_localPosition);

    B2:
        UnresolvedCall();
    }

    public void AdjustHereIconHeight(float yOffset)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    public void ChangeActiveHereIcon(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = PlayListWorldCell.CachedCanvasGroup;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void Hide(float duration, float delay)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B4:
        UnresolvedCall();
    }

    public void OnClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnClickGroupAreaButton(int toMoveGroupAreaId)
    {
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        return;
    }

    public void SetActiveAreaGroup(bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private UniTask SetActiveAreaGroupAsync(bool isActive, CancellationToken ct)
    {
        // Async MoveNext: 2172 bytes, 136 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x2
        // Async call: UnityEngine.Animator.GetNextAnimatorStateInfo x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.AnimatorStateInfo.IsName x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_activeInHierarchy x1
        // Generated implementations: 2, 2184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetActiveLimitedAreaView()
    {
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x8 == 0) goto B39;
        if (x0 != 0) goto B38;
        goto B39;

    B26:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B39;
        // cmp w20, #0
        UI.CustomTextMesh.SetActive(/* … */);
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;

    B38:
        TailJumpIndirect(x3);

    B39:
        UnresolvedCall();
    }

    public void SetHereIconRealityCollaboWorld()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    public void SetScale(float scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomUIParticle.SetScale);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetShowAlivableTimeText(bool show)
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
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w19, #0
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void SetUpShopIcons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B18;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B20;
        WorldMapShopIcon.SetUp(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B22;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(PlayListWorldCell.Data cellData)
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B70;
        if (x0 == 0) goto B70;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B70;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if (x22 != 0) goto B17;
        goto B70;

    B16:
        System.String.op_Equality(/* … */);
        if (x22 == 0) goto B70;

    B17:
        UnityEngine.GameObject.SetActive(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x21 == 0) goto B70;
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B70;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B70;
        CallIndirect(x9);

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B27:
        if (x0 == 0) goto B70;
        _ = MasterAreaModel.IsOutOfRing;
        goto B31;

    B29:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B30:

    B31:
        if (x22 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B70;
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 == 0) goto B70;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B70;
        CallIndirect(x9);
        PlayListWorldCell.SetActiveLimitedAreaView(/* … */);
        if (w8 == 0) goto B49;

    B36:
        PlayListWorldCell.UpdateWorldNameBase(/* … */);
        PlayListWorldCell.UpdateWorldNameLabel(/* … */);

    B37:
        if (x0 == 0) goto B70;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.GT) goto B42;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.Instantiate<object>(/* … */);

    B42:
        if (x0 == 0) goto B70;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.GT) goto B53;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;
        if (x21 == 0) goto B70;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B53;

    B49:
        if (x0 == 0) goto B70;
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 == 0) goto B53;
        if (w8 != 0) goto B36;
        goto B37;

    B53:
        PlayListWorldCell.SetupBalloon(/* … */);
        PlayListWorldCell.SetUpShopIcons(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x21 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B70;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B70;
        _ = MasterAreaModel.HasSubArea;
        if (w0 == 0) goto B69;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B70;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B70;
        _ = MasterAreaModel.Id;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        _ = MasterAreaModel.Id;
        if (x23 == 0) goto B70;
        if (x8 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B70;
        if (x0 == 0) goto B70;
        GroupAreaButton.Setup(/* … */);
        if (x0 == 0) goto B70;
        GroupAreaButton.Setup(/* … */);

    B69:
        return;

    B70:
        UnresolvedCall();
    }

    public void SetupAreaName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B62;

    B5:
        // cmp w21, w9
        if (ArmCondition.GE) goto B11;
        if (x9 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = MasterAreaModel.Name;
        if (x20 == 0) goto B62;
        CallIndirect(x9);
        if (x8 != 0) goto B5;
        goto B62;

    B11:

    B12:
        // cmp w22, w9
        if (ArmCondition.GE) goto B32;
        if (x0 == 0) goto B62;
        _ = TMPro.TMP_Text.rectTransform;
        if (x8 == 0) goto B62;
        // cmp w22, w9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B62;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B62;
        // cmp w22, w9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B62;
        CallIndirect(x9);
        if (x8 == 0) goto B62;
        // cmp w22, w9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B62;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B62;
        // cmp w22, w9
        if (ArmCondition.HS) goto B63;
        if (x0 == 0) goto B62;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B62;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 != 0) goto B12;
        goto B62;

    B32:
        if (x0 == 0) goto B62;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B62;
        if (w9 == 0) goto B63;
        if (x0 == 0) goto B62;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B62;
        if (w9 == 0) goto B63;
        if (x0 == 0) goto B62;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B62;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B62;
        if (w9 == 0) goto B63;
        if (x0 == 0) goto B62;
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B62;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B62;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B62;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B50:
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B59;

    B52:
        if (w8 == 0) goto B60;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        TailCall(CP.LogUtility.LogError);

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;

    B59:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    public void SetupBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = MasterAreaModel.IsOutOfRing;
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B37;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B13:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B21;

    B18:
        if (x0 != 0) goto B22;
        goto B38;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B21:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B22:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B38;
        // cmp w1, w8
        if (ArmCondition.GE) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        if (x21 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B38;
        WorldMapBalloon.SetupRealityCollaboWorldView(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    public void Show(float duration, float delay)
    {
        // Generated implementations: 2, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B4:
        UnresolvedCall();
    }

    public void ShowHereIconAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B9;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B9:
        UnresolvedCall();
    }

    public void SwitchBalloon()
    {
        if (x21 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.LT) goto B20;
        if (x21 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.LT) goto B12;

    B12:
        if (x20 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B21;
        // cmp w1, w8
        if (ArmCondition.GE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        WorldMapBalloon.ChangeTo(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B12;
        _ = MasterAreaModel.IsOutOfRing;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.set_localPosition(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateWorldNameBase(MasterAreaModel areaModel)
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
        if (x20 == 0) goto B26;
        _ = MasterAreaModel.AdditionalAreaType;
        // cmn w0, #1
        if (ArmCondition.EQ) goto B8;
        if (w0 == 0) goto B17;
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B26;
        goto B19;

    B8:
        if (x0 == 0) goto B26;
        UI.CustomImage.SetActive(/* … */);
        _ = MasterAreaModel.AdditionalAreaType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B11:
        if (w8 == 0) goto B24;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        goto B20;

    B17:
        if (x0 == 0) goto B26;
        // cmp w9, #1

    B19:
        AtlasImage.set_SpriteName(/* … */);

    B20:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        UnresolvedCall();
    }

    private void UpdateWorldNameLabel(MasterAreaModel areaModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        _ = MasterAreaModel.AdditionalAreaType;
        if (w0 != 0) goto B5;
        // cmp w9, #1

    B5:
        if (x21 == 0) goto B8;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private CanvasGroup get_CachedCanvasGroup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public PlayListWorldCell.Data get_CellData()
    {
        return Result();
    }

    public PlayListGroupAreaView get_GroupAreaView()
    {
        return Result();
    }

    public bool get_IsPlayingReleaseAnimation()
    {
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        if (w9 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    private void set_CellData(PlayListWorldCell.Data value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}

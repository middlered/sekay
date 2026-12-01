// Sekai.Mysekai.VisitTopIconButton
namespace Sekai.Mysekai;

class VisitTopIconButton
{
    public VisitTopIconButton()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (x8 == 0) goto B14;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private ValueTuple<bool, string> GetLockedInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsAnyCompetitionCurrentlyActive(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        goto B7;

    B6:

    B7:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private void IconAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetRelative<object>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void IconFaceIn(float fadeTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    private UniTask IconMoveIn(Vector3 movePosition, float moveTime, CancellationToken cancellationToken)
    {
        // Async MoveNext: 648 bytes, 34 blocks, 11 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOMove x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickButton(Action moveSiteMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B5:
        if (x0 == 0) goto B26;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B7:
        if (x20 == 0) goto B9;
        CallIndirect(x8);

    B9:
        if (x0 == 0) goto B11;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B11:
        if (x0 == 0) goto B13;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B13:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        TailCall(Unresolved);

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B35:
        return;

    B26:
        UnresolvedCall();
    }

    public void ResetIconState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B6:
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x20 == 0) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B10:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    private void SetIconImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B7;
        UnityEngine.UI.Image.set_sprite(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(Action<ButtonActionType> buttonTapAction, CancellationTokenSource cancellationTokenSource)
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B7:
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x21 == 0) goto B16;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B11:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        Mysekai.VisitTopIconButton.SetIconImage(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Mysekai.VisitTopIconButton.ResetIconState(/* … */);
        TailCall(Sekai.Mysekai.VisitTopIconButton.SetupLocked);

    B16:
        UnresolvedCall();
    }

    private void SetupLocked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        Mysekai.VisitTopIconButton.GetLockedInfo(/* … */);
        Extensions.GraphicExtensions.ShowDisable<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        if (x0 == 0) goto B11;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B11;
        UI.UIPartsCommonBalloon.Setup(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public UniTask ShowIcon(float intervalTime)
    {
        // Async MoveNext: 1196 bytes, 73 blocks, 28 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: Sekai.Mysekai.VisitTopIconButton.IconAnimation x1
        // Async call: Sekai.Mysekai.VisitTopIconButton.IconMoveIn x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}

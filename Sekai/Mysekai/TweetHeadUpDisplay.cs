// Sekai.Mysekai.TweetHeadUpDisplay
namespace Sekai.Mysekai;

class TweetHeadUpDisplay
{
    public TweetHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<bool, Vector3> CalculateCenterPosition()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp x0, x9
        if (ArmCondition.NE) goto B7;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;

    B7:

    B8:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B9:
        if (x0 == 0) goto B71;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B71;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 == 0) goto B71;
        MasterDataManager.GetMasterMysekaiFixtureCharacter2ds(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B15:
        if (x8 == 0) goto B71;
        if (x9 == 0) goto B71;
        // cmp w9, #1
        if (ArmCondition.LE) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B71;
        if (x0 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B49;
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Transform.position;
        goto B23;

    B32:
        if (x0 == 0) goto B71;
        _ = Mysekai.NPCAvatarPresenter.Position;
        goto B69;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B71;
        goto B70;

    B38:
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B51;
        _ = Mysekai.NPCAvatarPresenter.Position;
        goto B41;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        goto B60;
        goto B60;
        goto B60;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        if (x0 == 0) goto B71;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B71;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B71;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;

    B69:

    B70:
        goto B8;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B77;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Complete(/* … */);

    B7:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask HideAnimation(Action onEnd)
    {
        // Async MoveNext: 996 bytes, 48 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenExtensions.Complete x1
        // Async call: DG.Tweening.TweenExtensions.IsComplete x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 1008 bytes total.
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

    public void Initialize(TweetHUDEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        Mysekai.EventDispatcher.Register(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private bool IsNeedShow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #0xa
        if (ArmCondition.EQ) goto B9;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B10;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        Mysekai.HeadUpDisplayBase.IsBehindCamera(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void OnReceiveSelectingEvent(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        Mysekai.TweetHeadUpDisplay.SetSelecting(/* … */);
        TailCall(Sekai.Mysekai.TweetHeadUpDisplay.SetOnClickAction);
    }

    private void SetAlignment()
    {
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w8, #2
        TailCall(TMPro.TMP_Text.set_alignment);

    B3:
        UnresolvedCall();
    }

    public void SetOnClickAction(Action<bool> action)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        UnresolvedCall();
    }

    public void SetSelecting(bool isSelecting, MysekaiUniqueID uid)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B9:
        if (w21 == 0) goto B13;
        if (x0 == 0) goto B19;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B19;
        goto B16;

    B13:
        if (x0 == 0) goto B19;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B19;

    B16:
        UI.CustomImage.set_Alpha(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B19:
        UnresolvedCall();
    }

    private UniTask SetUp(TweetHUDEvent TweetHUDEvent)
    {
        // Async MoveNext: 1268 bytes, 84 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.HeadUpDisplayBase.Setup x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TalkData x1
        // Async call: Sekai.Mysekai.TweetHeadUpDisplay.IsNeedShow x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: TMPro.TMP_Text.set_alignment x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 1280 bytes total.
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

    private UniTask ShowAnimation()
    {
        // Async MoveNext: 1000 bytes, 55 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.TweenExtensions.Complete x1
        // Async call: DG.Tweening.TweenExtensions.IsComplete x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Update()
    {
        Mysekai.TweetHeadUpDisplay.IsNeedShow(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        Mysekai.TweetHeadUpDisplay.CalculateCenterPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.TweetHeadUpDisplay.UpdateScale);

    B10:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void UpdateScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = UnityEngine.Screen.height;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B16;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        // fcmp s1, s2
        if (ArmCondition.GE) goto B21;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

    B21:
        // fcmp s1, s2
        // fcmp s1, #0.0
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

    B16:
        UnresolvedCall();
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

}

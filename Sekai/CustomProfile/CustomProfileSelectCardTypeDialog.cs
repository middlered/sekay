// Sekai.CustomProfile.CustomProfileSelectCardTypeDialog
namespace Sekai.CustomProfile;

class CustomProfileSelectCardTypeDialog
{
    public CustomProfileSelectCardTypeDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 4, 768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B12;
        DeckCardView.SetActiveFrameMask(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectCardTypeDialog.SetupFullSizeImageCoverMoviePlayer);

    B12:
        UnresolvedCall();
    }

    protected override void CloseAnimation()
    {
        // Generated implementations: 1, 292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ColorFader.Play);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private UniTask DestroyAsync()
    {
        // Async MoveNext: 1064 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.DialogBase.Destroy x1
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnChangeSelectType(CardMemberType type)
    {
        if (x0 == 0) goto B6;
        // cmp w1, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #2
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickCancel(/* … */);
        if (x8 == 0) goto B4;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x8 == 0) goto B4;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void OnToggleValueChanged(CustomToggle toggle, bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B2:
        if (x22 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 != 0) goto B13;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B2;

    B9:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B16;

    B13:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private UniTask PlayMemorialAnimationsAsync()
    {
        // Async MoveNext: 1704 bytes, 113 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.PlayAsync x1
        // Async call: Sekai.DeckCardView.PlayMemorialAnimationAsync x1
        // Async call: Sekai.DeckCardView.get_NeedsMoviePlayback x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.UIPartsCardIllustMemorialAnimation.Activate x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Refresh(int cardId, bool useAfterSpecialTrainig, bool useMemorial)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        if (x22 == 0) goto B8;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        CustomProfile.CustomProfileSelectCardTypeDialog.OnChangeSelectType(/* … */);
        if (w20 == 0) goto B22;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        CardUtility.GetMasterCard(/* … */);
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x21 == 0) goto B8;
        CardMemorialMovieDataCreator.Create(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B22:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupFullSizeImageCoverMoviePlayer()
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B11;
        UIPartsCardIllustMemorialAnimation.Setup(/* … */);
        if (x0 == 0) goto B11;
        _ = UIPartsCardSmallStill.ThumbnailImage;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.SetMoviePlayer);

    B11:
        UnresolvedCall();
    }

    private UniTask StopMoviesAsync()
    {
        // Async MoveNext: 1192 bytes, 75 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.StopAsync x1
        // Async call: Sekai.DeckCardView.StopMovieAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Action<CardMemberType, bool> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<CardMemberType, bool> value)
    {
        TailCall(Unresolved);
    }

}

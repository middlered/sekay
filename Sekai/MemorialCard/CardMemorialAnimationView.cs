// Sekai.MemorialCard.CardMemorialAnimationView
namespace Sekai.MemorialCard;

class CardMemorialAnimationView
{
    public CardMemorialAnimationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static void ApplyTexture(CustomRawImage img, Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public UniTask DisposeAllMoviesAsync()
    {
        // Async MoveNext: 2068 bytes, 141 blocks, 57 conditional branches.
        // Async call: Sekai.CriMoviePlayer.DisposeAsync x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DisposeUpCutMovieAsync(int upCutIndex)
    {
        // Async MoveNext: 1200 bytes, 73 blocks, 29 conditional branches.
        // Async call: Sekai.CriMoviePlayer.DisposeAsync x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.GetUpCutPlayer x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private CriMoviePlayer GetUpCutPlayer(int upCutIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LE) goto B5;

    B4:
        return Result();

    B5:
        return Result();
    }

    public void Initialize(Action<string> onPlaySe, Action onPlayMainVideo, Action onPlayMemorialVoice, Action<int, float> onPrepareUpCut, Action<int> onPlayUpCut, Action<int> onEndUpCut)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        MemorialCard.CardMemorialAnimationView.StopAnimators(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w9 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B12:
        UnresolvedCall();
        if (w9 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        if (x0 == 0) goto B18;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B16:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x19 == 0) goto B18;
        TailCall(TMPro.TMP_Text.set_font);

    B18:
        UnresolvedCall();
    }

    public UniTask LoadMainMovieAsync(CriMoviePlayerData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x0 == 0) goto B10;
        CriMoviePlayer.Load(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public UniTask LoadUpCutMovieAsync(int upCutIndex, CriMoviePlayerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 31)) != 0) goto B6;
        if (x9 == 0) goto B6;
        // cmp w10, w21
        if (ArmCondition.LE) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B11:
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B13:
        if (x20 == 0) goto B15;
        CriMoviePlayer.Load(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void OnSkipButtonClicked()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void PlayAnimators(string stateName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Animator.Play);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Animator.Play(/* … */);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public UniTask PlayMainMovieAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x0 == 0) goto B11;
        CriMoviePlayer.Activate(/* … */);
        if (x0 == 0) goto B11;
        CriMoviePlayer.Play(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public UniTask PlayUpCutMovieAsync(int upCutIndex, CancellationToken ct)
    {
        // Async MoveNext: 1064 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.CriMoviePlayer.Activate x1
        // Async call: Sekai.CriMoviePlayer.Play x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.GetUpCutPlayer x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1076 bytes total.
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

    public UniTask PrepareUpCutSeekAsync(int upCutIndex, int startFrame, CancellationToken ct)
    {
        // Async MoveNext: 840 bytes, 45 blocks, 16 conditional branches.
        // Async call: Sekai.CriMoviePlayer.SeekAsync x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.GetUpCutPlayer x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 852 bytes total.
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

    public void SetBeforeCardTexture(Texture texture)
    {
        MemorialCard.CardMemorialAnimationView.ApplyTexture(/* … */);
        TailCall(Sekai.MemorialCard.CardMemorialAnimationView.ApplyTexture);
    }

    public void SetEffectAnimatorController(RuntimeAnimatorController controller)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Animator.set_runtimeAnimatorController);

    B12:
        UnresolvedCall();
    }

    public void SetMemorialPhrase(string phrase)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetSkipAction(Action onSkip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetSkipButtonInteractable(bool interactable)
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
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B8:
        UnresolvedCall();
    }

    public void SetVisible(bool visible)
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
        if (x0 == 0) goto B8;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        UnresolvedCall();
    }

    public void SetupOrderInLayer(int baseOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        CP.OrderInLayerSetter.set_OrderInLayer(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void StopAnimators()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}

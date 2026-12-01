// Sekai.CharacterRankExpRewardDialog
namespace Sekai;

class CharacterRankExpRewardDialog
{
    public CharacterRankExpRewardDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    protected override void CloseAnimation()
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
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B12;
        ColorFader.Play(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void Finish()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x2);
    }

    protected override void OnClickOK()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        CP.SystemUtility.SafeCallback(/* … */);
        TailJumpIndirect(x2);

    B5:
        return;
    }

    public void OnClickScreen()
    {
        if (x0 == 0) goto B8;
        CharacterRankExpLayout.IsPlay(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B8;
        CharacterRankExpLayout.Stop(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CharacterRankExpLayout.Setup);

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void OnFinishedAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x2);
    }

    protected override void OpenAnimation()
    {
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
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B12;
        ColorFader.Play(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void PlayExpAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.CharacterRankExpLayout.Play);

    B6:
        UnresolvedCall();
    }

    public void Setup(int characterId, int startTotalExp, int endTotalExp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CharacterRankExpLayout.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B11;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B18;

    B17:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B21;

    B18:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B17;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;
        UnresolvedCall();

    B21:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask ShowCharacterRankExpRewardDialog(int characterId, UserCharacter beforeCharacter, UserCharacter currentCharacter)
    {
        // Async MoveNext: 1420 bytes, 83 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CharacterRankExpRewardDialog.Setup x1
        // Async call: Sekai.LevelUtility.GetLvMax x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Update()
    {
        return;
    }

}

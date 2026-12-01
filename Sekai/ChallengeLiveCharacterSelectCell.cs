// Sekai.ChallengeLiveCharacterSelectCell
namespace Sekai;

class ChallengeLiveCharacterSelectCell
{
    public ChallengeLiveCharacterSelectCell()
    {
        TailCall(Sekai.CharacterSelectCellBase..ctor);
    }

    private void InitializeTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B36;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B12;
        goto B36;

    B11:
        CallIndirect(x8);
        if (x8 == 0) goto B36;

    B12:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B28;
        goto B36;

    B27:
        CallIndirect(x8);
        if (x8 == 0) goto B36;

    B28:
        if (x19 == 0) goto B36;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        TailJumpIndirect(x2);

    B36:
        UnresolvedCall();
    }

    public void PlayUnlock(Action onFinished)
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator PlayUnlockCore(Action onFinished)
    {
        // Generated implementations: 6, 1040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetLockIcon(bool first)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        // cmp w19, #0
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if ((w19 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B13;
        CallIndirect(x9);

    B7:
        if (x0 == 0) goto B13;
        _ = UI.UITextureLoader.RawImage;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        UnresolvedCall();
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        if (x20 == 0) goto B16;
        if (x21 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.GetCurrentChallengeLiveSoloStages(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        ChallengeLiveStageGauge.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterChallengeLiveCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        UserDataManager.GetReleaseCondition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x8, #0
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        TailCall(Sekai.ChallengeLiveCharacterSelectCell.InitializeTween);

    B34:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetupTween(TweenAlpha refenceTween)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        return Result();
    }

    private void set_IsLock(bool value)
    {
        return;
    }

}

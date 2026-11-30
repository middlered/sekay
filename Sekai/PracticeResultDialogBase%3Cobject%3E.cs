// Sekai.PracticeResultDialogBase<object>
namespace Sekai;

class PracticeResultDialogBase<object>
{
    static PracticeResultDialogBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
    }

    protected PracticeResultDialogBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void InitializeAnimation()
    {
        if (x0 == 0) goto B2;
        SubWindowDialog.InitializeAnimation(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    protected virtual void InitializeView()
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UIPartsNumberChanger.SetUp(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        TailCall(Sekai.DeckCardViewBase.set_EnableToutch);

    B6:
        UnresolvedCall();
    }

    public void OnClickScreen()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B4:
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected void OnCompletedAnimation()
    {
        return;
    }

    protected void OnEffectEvent()
    {
        CallIndirect(x9);
        TailCall(Sekai.PracticeResultDialogBase<object>.PlayVoice);
    }

    protected override void OnFinishOpenAnimation()
    {
        if (x0 == 0) goto B2;
        DialogBase.OnFinishOpenAnimation(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private UniTask PlayAnimation()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void PlayVoice()
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        SoundManager.StopVoiceAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        SoundManager.UnloadSoundBundle(/* … */);

    B6:
        if (x0 == 0) goto B21;
        _ = DataShipBase.MasterCharacter;
        if (x0 == 0) goto B21;
        _ = DataShipBase.MasterCard;
        CharacterUtility.LoadSystemVoice(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B11:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B14:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B21;
        _ = DataShipBase.MasterCharacter;
        if (x0 == 0) goto B21;
        _ = DataShipBase.MasterCard;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.CharacterUtility.PlaySystemVoice);

    B21:
        UnresolvedCall();
    }

    public void Setup(T data)
    {
        UnresolvedCall();
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    protected virtual void SetupEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailJumpIndirect(x4);

    B4:
        UnresolvedCall();
    }

    protected virtual void SetupEffectView()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsNumberChanger.SetUpChangeAfterColorFormat);

    B3:
        UnresolvedCall();
    }

    protected void Skip()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

    protected virtual string get_VoicePrefix()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}

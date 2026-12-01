// Sekai.PracticeResultCountUpEffectBase
namespace Sekai;

class PracticeResultCountUpEffectBase
{
    protected PracticeResultCountUpEffectBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.PracticeResultEffectBase..ctor);
    }

    public override UniTask Play()
    {
        // Async MoveNext: 2412 bytes, 150 blocks, 73 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Sekai.PracticeResultEffectBase.PlayAnimator x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(PracticeResultSubWindowDialog.DataShip dataShip, Action onEffect, Action onCompleted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        PracticeResultEffectBase.Setup(/* … */);
        CallIndirect(x9);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

    public override void Skip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PracticeResultEffectBase.Skip(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.StopSE(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        if (x8 == 0) goto B24;
        // cmp w9, w1
        if (ArmCondition.GE) goto B22;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator UpdateCardLvExpCountUp()
    {
        // Generated implementations: 6, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void UpdateCardLvGauge(int lvNow, int lvMax, int expNow, int expNeedNowLv, int expNeedNextLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w24, w23
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void UpdateDisplay(int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        CallIndirect(x9);
        // cmp w8, w0
        if (ArmCondition.GE) goto B30;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B29;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);

    B10:
        if (x0 == 0) goto B27;
        UnityEngine.Animator.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        SoundManager.PlaySEOneShot(/* … */);

    B29:
        goto B31;

    B30:

    B31:
        CallIndirect(x9);
        PaletteUtility.GetColorCode(/* … */);
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.String.Concat(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x0 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        PracticeResultCountUpEffectBase.UpdateCardLvGauge(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    protected override string get_PlayStateName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}

// Sekai.GachaAppealContentSeqItem
namespace Sekai;

class GachaAppealContentSeqItem
{
    public GachaAppealContentSeqItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Destroy()
    {
        if (x19 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UIPartsGachaMovieContent.Destroy(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected virtual void Finish()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private IEnumerator FinishTimerCoroutine(float duration)
    {
        // Generated implementations: 6, 396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public virtual void ForceFinish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B13;
        UIPartsGachaMovieContent.ForceFinish(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        CP.SystemUtility.StopCoroutine(/* … */);
        if (w8 == 0) goto B12;

    B11:
        return;

    B12:
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        CP.SystemUtility.StopCoroutine(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B8;

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B7:
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.GE) goto B13;

    B8:
        if (x20 == 0) goto B14;
        UIPartsGachaMovieContent.Initialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        UIPartsGachaMovieContent.Load(/* … */);

    B16:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        goto B7;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void PauseFinishTimer()
    {
        return;
    }

    public void PauseMovies()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B18;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x19 == 0) goto B19;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B15:
        if (x19 == 0) goto B19;
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        CallIndirect(x9);
        goto B5;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public virtual void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B14;
        UIPartsGachaMovieContent.Play(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B7:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        CP.SystemUtility.StopCoroutine(/* … */);
        if (w8 != 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B23:
        return;

    B14:
        UnresolvedCall();
    }

    public virtual void PostProcess()
    {
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UIPartsGachaMovieContent.Stop(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public virtual void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        UIPartsGachaMovieContent.Initialize(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void ResumeFinishTimer()
    {
        return;
    }

    public void ResumeMovies()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B18;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x19 == 0) goto B19;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B15:
        if (x19 == 0) goto B19;
        // cmp w8, #4
        if (ArmCondition.NE) goto B5;
        CallIndirect(x9);
        goto B5;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public virtual void Stop()
    {
        if (x20 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UIPartsGachaMovieContent.Stop(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public virtual void UnloadAll()
    {
        if (x21 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x20 == 0) goto B7;
        UIPartsGachaMovieContent.Stop(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public GachaAppealContentSeqItem.State get_CurrentState()
    {
        return Result();
    }

    public Action<GachaAppealContentSeqItem> get_OnFinished()
    {
        return Result();
    }

    protected void set_CurrentState(GachaAppealContentSeqItem.State value)
    {
        return;
    }

    public void set_OnFinished(Action<GachaAppealContentSeqItem> value)
    {
        TailCall(Unresolved);
    }

}

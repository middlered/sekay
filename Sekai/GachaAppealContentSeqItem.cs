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

    public virtual void ForceFinish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B11;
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

    B7:
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.GE) goto B13;

    B8:
        if (x20 == 0) goto B14;
        UIPartsGachaMovieContent.Initialize(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UIPartsGachaMovieContent.Load(/* … */);

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public virtual void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        CP.SystemUtility.StopCoroutine(/* … */);
        if (w8 == 0) goto B11;
        return;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        UnresolvedCall();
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

// Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>
namespace Sekai.MusicScoreMaker.OutGame.Common.Content;

class ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>
{
    protected ContentPresenterBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask BootAsync(Defines.ApplyContentType applyContentType, bool enableBack, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual IContentBootData CreateDefaultBootData()
    {
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public virtual void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public UniTask ExitAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IContentBootData GetBootData()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    protected virtual void OnPause()
    {
        return;
    }

    protected virtual UniTask OnPostBootAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask OnPostExitAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask OnPostSetupAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask OnPreBootAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask OnPreExitAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask OnPreSetupAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected virtual void OnResume()
    {
        return;
    }

    public virtual void OnWillExit()
    {
        return;
    }

    public UniTask PauseAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask PlayBootAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected UniTask PlayExitAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected virtual UniTask PlayPostResumeAnimationAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void PushContentWithTapGuard(Defines.ContentType contentType, IContentBootData bootData)
    {
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask PushContentWithTapGuardAsync(Defines.ContentType contentType, IContentBootData bootData, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ResumeAsync(CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetBootData(IContentBootData bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 != 0) goto B12;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B13:
        UnresolvedCall();

    B14:
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();

    B15:
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        goto B14;
    }

    public UniTask SetupAsync(IScreenNavigator screenNavigator, IContentNavigator contentNavigator, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsBooted()
    {
        UnresolvedCall();
        return Result();
    }

    public bool get_IsPaused()
    {
        UnresolvedCall();
        return Result();
    }

}

// Sekai.Streaming.ArchiveFileLoader
namespace Sekai.Streaming;

class ArchiveFileLoader
{
    protected ArchiveFileLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual IEnumerator LoadAllFramesAsync()
    {
        // Generated implementations: 6, 344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public virtual IEnumerator LoadChapterFramesAsync(int chapter)
    {
        // Generated implementations: 6, 520 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public virtual IEnumerator LoadFinishPreDataAsync()
    {
        // Generated implementations: 6, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public virtual IEnumerator LoadFramesAsync(long start, long end)
    {
        // Generated implementations: 7, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public virtual IEnumerator LoadPreDataAsync(Action<bool> onFinish)
    {
        // Generated implementations: 6, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected void OnDiskFullError(string path)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected void OnLoadedFrames(ReplayFrameDataCache cache)
    {
        if (x8 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        if (x1 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B5:
        TailCall(Sekai.Streaming.ReplayFrameDataCache.RestoreCache);

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        TailCall(Sekai.Streaming.ReplayFrameDataCache.RestoreCache);

    B8:
        UnresolvedCall();
    }

    protected void OnLoadedHeader(ArchiveHeader header)
    {
        Streaming.ArchiveFileLoader.set_Header(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public bool get_Aborted()
    {
        return Result();
    }

    public Action<string> get_DiskFullErrorAction()
    {
        return Result();
    }

    public Action<bool> get_FinishFrameAction()
    {
        return Result();
    }

    public Action<ReplayFrameDataCache> get_FrameAction()
    {
        return Result();
    }

    public ArchiveHeader get_Header()
    {
        return Result();
    }

    public Action<ArchiveHeader> get_HeaderAction()
    {
        return Result();
    }

    protected void set_Aborted(bool value)
    {
        return;
    }

    public void set_DiskFullErrorAction(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_FinishFrameAction(Action<bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_FrameAction(Action<ReplayFrameDataCache> value)
    {
        TailCall(Unresolved);
    }

    protected void set_Header(ArchiveHeader value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w22, #1
        if (ArmCondition.LT) goto B16;
        if (x9 == 0) goto B16;
        if (x9 == 0) goto B16;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TimeUtil.SecToTicks(/* … */);
        if (x8 == 0) goto B24;
        if (x27 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;

    B9:
        if (x24 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B24;
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B9;
        goto B36;

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B24;
        TailCall(Unresolved);

    B18:
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B36;
        TailCall(System.Array.Clear);

    B22:

    B36:
        return;

    B24:
        UnresolvedCall();
    }

    public void set_HeaderAction(Action<ArchiveHeader> value)
    {
        TailCall(Unresolved);
    }

}

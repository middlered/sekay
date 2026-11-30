// Sekai.Mysekai.MysekaiGateSkinListCell.ViewData
namespace Sekai.Mysekai;

class MysekaiGateSkinListCell.ViewData
{
    public ViewData(int mysekaiGateSkinId, bool isSetting, bool isSelected, bool isLocked, bool isAbleToRelease, bool isAbleToSetup, Action onSelected, string thumbnailAssetBundleName, string thumbnailFileName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public UniTask InvokeOnReleasedAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1028 bytes, 63 blocks, 28 conditional branches.
        // Generated implementations: 2, 1040 bytes total.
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

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void SetupOnReleased(Func<CancellationToken, UniTask> onReleased)
    {
        TailCall(Unresolved);
    }

    public bool get_IsAbleToRelease()
    {
        return Result();
    }

    public bool get_IsLocked()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsSetting()
    {
        return Result();
    }

    public int get_MysekaiGateSkinId()
    {
        return Result();
    }

    private Func<CancellationToken, UniTask> get_OnReleased()
    {
        return Result();
    }

    public Action get_OnSelected()
    {
        return Result();
    }

    public bool get_ShowsNotSetupInfo()
    {
        return Result();
    }

    public string get_ThumbnailAssetBundleName()
    {
        return Result();
    }

    public string get_ThumbnailFileName()
    {
        return Result();
    }

    private void set_OnReleased(Func<CancellationToken, UniTask> value)
    {
        TailCall(Unresolved);
    }

}

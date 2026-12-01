// Sekai.MusicScoreMaker.OutGame.Common.CategoryTabItem
namespace Sekai.MusicScoreMaker.OutGame.Common;

class CategoryTabItem
{
    static CategoryTabItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public CategoryTabItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.GenericTabItem<object>..ctor);
    }

    public override void ApplySelected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.GenericTabItem<object>.ApplySelected(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        _ = UI.GenericTabItem<object>.IsSelected;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B8;
        // cmp w19, #0
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public override UniTask OnDeselectedAsync(CancellationToken ct)
    {
        // Async MoveNext: 2408 bytes, 149 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2420 bytes total.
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

    public override UniTask OnSelectedAsync(CancellationToken ct)
    {
        // Async MoveNext: 2408 bytes, 149 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2420 bytes total.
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

    protected override void OnSetupInternal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.GenericTabItem<object>.OnSetupInternal(/* … */);
        _ = UI.GenericTabItem<object>.IsSelected;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        TailCall(Sekai.Extensions.AnimatorExtensions.Skip);
    }

    protected override void RefreshInternal()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}

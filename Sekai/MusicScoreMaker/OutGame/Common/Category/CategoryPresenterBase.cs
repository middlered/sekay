// Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase
namespace Sekai.MusicScoreMaker.OutGame.Common.Category;

class CategoryPresenterBase
{
    protected CategoryPresenterBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask ChangeContentAsync(Defines.ContentType nextType, IContentBootData bootData, CancellationToken ct)
    {
        // Async MoveNext: 944 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.ChangeContentCoreAsync x1
        // Generated implementations: 2, 956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ChangeContentCoreAsync(Defines.ContentType nextType, IContentBootData bootData, bool pushToStack, CancellationToken ct)
    {
        // Async MoveNext: 4348 bytes, 270 blocks, 111 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.GetOrCreateContentAsync x2
        // Async call: System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Generated implementations: 2, 4360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public virtual void Dispose()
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
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B28;
        if (x9 == 0) goto B5;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;
        goto B5;

    B19:
        goto B6;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B40;
        MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>.ReleaseAll(/* … */);

    B40:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IContentPresenter GetCurrentContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private UniTask<IContentPresenter> GetOrCreateContentAsync(Defines.ContentType contentType, CancellationToken ct)
    {
        // Async MoveNext: 1672 bytes, 101 blocks, 41 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>.GetOrCreate x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask OnEnterAsync(CancellationToken ct)
    {
        // Async MoveNext: 3008 bytes, 198 blocks, 86 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 3020 bytes total.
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

    public UniTask OnExitAsync(CancellationToken ct)
    {
        // Async MoveNext: 1900 bytes, 125 blocks, 54 conditional branches.
        // Async call: System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1912 bytes total.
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

    public virtual void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if (x8 == 0) goto B11;

    B3:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B13;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:

    B13:
        CallIndirect(x8);

    B14:
        return;
    }

    public UniTask PushContentAsync(Defines.ContentType nextType, IContentBootData bootData, CancellationToken ct)
    {
        // Async MoveNext: 944 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.ChangeContentCoreAsync x1
        // Generated implementations: 2, 956 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask RequestBackAsync(CancellationToken ct)
    {
        // Async MoveNext: 4772 bytes, 312 blocks, 128 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.GetOrCreateContentAsync x2
        // Async call: System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.TryPeek x1
        // Async call: System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.TryPop x1
        // Async call: System.String.Format x2
        // Generated implementations: 2, 4784 bytes total.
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

    protected UniTask SetupAsync(IScreenNavigator screenNavigator, Defines.ContentType defaultContentType, IContentBootData customBootData, CancellationToken ct)
    {
        // Async MoveNext: 1460 bytes, 81 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.GetOrCreateContentAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryView.Setup x1
        // Async call: System.String.Format x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync(IScreenNavigator screenNavigator, Defines.ContentType defaultContentType, CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.SetupAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupForCustomInitialContentAsync(IScreenNavigator screenNavigator, ContentNavigationData initialContent, ContentNavigationData[] contentsToAddToHistory, CancellationToken ct)
    {
        // Async MoveNext: 1152 bytes, 79 blocks, 34 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.SetupAsync x1
        // Async call: System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push x1
        // Generated implementations: 2, 1164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsEnableBackContent()
    {
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public IScreenNavigator get_ScreenNavigator()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}

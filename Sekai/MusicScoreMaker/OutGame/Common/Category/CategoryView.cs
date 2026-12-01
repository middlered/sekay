// Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryView
namespace Sekai.MusicScoreMaker.OutGame.Common.Category;

class CategoryView
{
    public CategoryView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ClearContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>.ReleaseAll);

    B4:
        return;
    }

    public GameObject CreateContent(Defines.ContentType contentType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>.GetOrCreate(/* … */);

    B4:
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>.ReleaseAll);

    B4:
        return;
    }

    public UniTask HideAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        return;

    B13:
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<MusicScoreMaker.OutGame.Common.GameObjectPool<__Il2CppFullySharedGenericStructType>>(/* … */);
        TailCall(Unresolved);
    }

    public UniTask ShowAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

}

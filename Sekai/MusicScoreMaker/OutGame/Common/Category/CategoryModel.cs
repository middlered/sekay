// Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryModel
namespace Sekai.MusicScoreMaker.OutGame.Common.Category;

class CategoryModel
{
    public CategoryModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ClearContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public bool IsEnableBack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public void PushContent(ContentNavigationData historyData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push);

    B4:
        UnresolvedCall();
    }

    public bool TryPeekContent(out ContentNavigationData historyData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.TryPeek);

    B4:
        UnresolvedCall();
    }

    public bool TryPopContent(out ContentNavigationData historyData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.TryPop);

    B4:
        UnresolvedCall();
    }

    public Defines.ContentType get_CurrentContentType()
    {
        return Result();
    }

    public void set_CurrentContentType(Defines.ContentType value)
    {
        return;
    }

}

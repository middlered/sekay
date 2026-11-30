// Sekai.PublishedFilteredData
namespace Sekai;

class PublishedFilteredData
{
    public PublishedFilteredData()
    {
        TailCall(System.Object..ctor);
    }

    public int GetPublishedAdIndex()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    public void SetData(int[] publishedAdList)
    {
        TailCall(Unresolved);
    }

    public void SetPublishedAd(int publishedAd)
    {
        return;
    }

    public bool get_IsAD()
    {
        // cmp w8, #1
        return Result();
    }

    public int get_PublishedAd()
    {
        return Result();
    }

    public int[] get_PublishedAdList()
    {
        return Result();
    }

    public List<string> get_PublishedAdStringList()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public void set_PublishedAd(int value)
    {
        return;
    }

    public void set_PublishedAdList(int[] value)
    {
        TailCall(Unresolved);
    }

}

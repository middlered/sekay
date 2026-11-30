// Sekai.SnippetMasterCacheUtility
namespace Sekai;

class SnippetMasterCacheUtility
{
    public static T LoadFromStorage<T>(string loadPath)
    {
        if (x26 != 0) goto B3;
        UnresolvedCall();
        if (x26 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.LoadFromCustomPath<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void SaveToStorage<T>(T data, string savePath)
    {
        if (x25 != 0) goto B3;
        UnresolvedCall();
        if (x25 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w26, #0
        UnresolvedCall();
        if (w8 == 0) goto B6;
        if ((w26 & (1UL << 31)) != 0) goto B7;

    B5:
        goto B8;

    B6:
        UnresolvedCall();
        if ((w26 & (1UL << 31)) == 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        PersistentDataUtility.SaveToCustomPath<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

}

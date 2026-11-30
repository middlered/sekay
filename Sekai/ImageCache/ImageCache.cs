// Sekai.ImageCache.ImageCache
namespace Sekai.ImageCache;

class ImageCache
{
    public ImageCache()
    {
        TailCall(System.Object..ctor);
    }

    public Texture2D ConvertToTex2D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImageCache.ImageCache.GetSizeOfImage(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        UnityEngine.ImageConversion.LoadImage(/* … */);
        return Result();
    }

    public void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.PersistentDataUtility.DeleteSpecifiedFile<__Il2CppFullySharedGenericType>);
    }

    private ValueTuple<int, int> GetSizeOfImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, #0x10
        // cmp w10, #0x10
        if (ArmCondition.EQ) goto B6;
        // cmp w9, #0x14
        // cmp w9, #0x14
        if (ArmCondition.EQ) goto B6;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void Save()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.PersistentDataUtility.SaveIntoNewDirectory<__Il2CppFullySharedGenericType>);
    }

}

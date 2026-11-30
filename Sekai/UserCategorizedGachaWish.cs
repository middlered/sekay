// Sekai.UserCategorizedGachaWish
namespace Sekai;

class UserCategorizedGachaWish
{
    public UserCategorizedGachaWish()
    {
        TailCall(System.Object..ctor);
    }

    public GachaDetailWishType get_CategorizedWishType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #0
        return Result();
    }

}

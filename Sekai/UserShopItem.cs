// Sekai.UserShopItem
namespace Sekai;

class UserShopItem
{
    public UserShopItem()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsSale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

}

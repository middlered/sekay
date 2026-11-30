// Sekai.MasterCardExtensions
namespace Sekai;

class MasterCardExtensions
{
    public static bool HasUserCard(MasterCard self)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UserDataManager.GetCard(/* … */);
        // cmp x0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

}

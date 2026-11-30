// Sekai.CheerfulCarnival.PutUserFinishLiveResponce
namespace Sekai.CheerfulCarnival;

class PutUserFinishLiveResponce
{
    public PutUserFinishLiveResponce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public LiveStatusType get_LiveStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

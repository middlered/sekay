// Sekai.CheerfulCarnival.UserCheerfulCarnivalBehaviours
namespace Sekai.CheerfulCarnival;

class UserCheerfulCarnivalBehaviours
{
    public UserCheerfulCarnivalBehaviours()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public BehaviourType get_Type()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

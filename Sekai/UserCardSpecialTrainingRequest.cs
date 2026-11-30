// Sekai.UserCardSpecialTrainingRequest
namespace Sekai;

class UserCardSpecialTrainingRequest
{
    public UserCardSpecialTrainingRequest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

}

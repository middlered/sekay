// Sekai.UserFriendInvitationCampaign
namespace Sekai;

class UserFriendInvitationCampaign
{
    public UserFriendInvitationCampaign()
    {
        TailCall(System.Object..ctor);
    }

    public FriendInvitationType get_InvitationType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

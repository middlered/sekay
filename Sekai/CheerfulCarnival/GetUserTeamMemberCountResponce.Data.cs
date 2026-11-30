// Sekai.CheerfulCarnival.GetUserTeamMemberCountResponce.Data
namespace Sekai.CheerfulCarnival;

class GetUserTeamMemberCountResponce.Data
{
    public Data()
    {
        TailCall(System.Object..ctor);
    }

    public CheerfulCarnivalTeamRecruitStatus get_TeamStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

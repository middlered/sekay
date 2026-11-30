// Sekai.UserCostume3DStatus
namespace Sekai;

class UserCostume3DStatus
{
    public UserCostume3DStatus()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        TailCall(CP.TextUtility.Intern);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public CostumeStatus get_Status()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

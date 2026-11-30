// Sekai.UserTutorial
namespace Sekai;

class UserTutorial
{
    public UserTutorial()
    {
        TailCall(System.Object..ctor);
    }

    public TutorialManager.Status get_TutorialStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

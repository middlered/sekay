// Sekai.MasterGameCharacterUnit3DMotion
namespace Sekai;

class MasterGameCharacterUnit3DMotion
{
    public MasterGameCharacterUnit3DMotion()
    {
        TailCall(System.Object..ctor);
    }

    public CharacterMotionType get_MotionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

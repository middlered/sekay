// Sekai.MasterCardParameter
namespace Sekai;

class MasterCardParameter
{
    public MasterCardParameter()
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

    public CardParameterType get_CardParameterType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}

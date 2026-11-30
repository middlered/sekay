// Sekai.MasterCharacter3D
namespace Sekai;

class MasterCharacter3D
{
    public MasterCharacter3D()
    {
        TailCall(System.Object..ctor);
    }

    public UnitType GetUnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public void OnAfterDeserialize()
    {
        if (x0 == 0) goto B3;
        System.String.Intern(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;

    B2:
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}

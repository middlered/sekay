// Sekai.MasterActionSet
namespace Sekai;

class MasterActionSet
{
    public MasterActionSet()
    {
        TailCall(System.Object..ctor);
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

    public ArchiveDisplayType get_ArchiveDisplayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_ExistsScenario()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

}

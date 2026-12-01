// Sekai.MasterReleaseCondition
namespace Sekai;

class MasterReleaseCondition
{
    public MasterReleaseCondition()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if (x8 == 0) goto B5;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public ReleaseConditionType get_ReleaseConditionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public DateTime get_ReleaseConditionTypeDate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);
    }

}

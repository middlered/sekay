// Sekai.MasterCardSkillCost
namespace Sekai;

class MasterCardSkillCost
{
    public MasterCardSkillCost()
    {
        TailCall(System.Object..ctor);
    }

    public void ConvertUnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:
        System.String.Intern(/* … */);

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        MasterCardSkillCost.ConvertUnitType(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;
        return;

    B3:
        return;

    B4:
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public void SetPracticeCostTargetType()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;
        return;

    B3:
        return;

    B4:
        return;
    }

    public PracticeCostTargetType get_PracticeCostTargetType()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_PracticeCostTargetType(PracticeCostTargetType value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}

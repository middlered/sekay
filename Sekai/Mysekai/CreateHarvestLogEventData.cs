// Sekai.Mysekai.CreateHarvestLogEventData
namespace Sekai.Mysekai;

class CreateHarvestLogEventData
{
    public CreateHarvestLogEventData(MysekaiUniqueID targetObjectUid, StaminaData useStamina, MasterMysekaiTool masterMysekaiTool, int damage, bool isLastAttack)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsLastAttack()
    {
        return Result();
    }

    public MasterMysekaiTool get_MasterMysekaiTool()
    {
        return Result();
    }

    public int get_TargetObjectDamage()
    {
        return Result();
    }

    public MysekaiUniqueID get_TargetObjectUid()
    {
        return Result();
    }

    public StaminaData get_UseStamina()
    {
        return Result();
    }

    private void set_IsLastAttack(bool value)
    {
        return;
    }

    private void set_MasterMysekaiTool(MasterMysekaiTool value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetObjectDamage(int value)
    {
        return;
    }

    private void set_TargetObjectUid(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

    private void set_UseStamina(StaminaData value)
    {
        return;
    }

}

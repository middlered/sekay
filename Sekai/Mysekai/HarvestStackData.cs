// Sekai.Mysekai.HarvestStackData
namespace Sekai.Mysekai;

class HarvestStackData
{
    public HarvestStackData(HarvestObjectModel harvestObjectModel, MasterMysekaiTool masterMysekaiTool, StaminaData useStamina, int damage, bool isLastAttack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B7;
        Mysekai.HarvestObjectModel.Copy(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        if (x24 == 0) goto B7;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public MysekaiConstants.HarvestActionStackType get_ActionStackType()
    {
        return Result();
    }

    public HarvestObjectModel get_HarvestObjectModel()
    {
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

    public int get_SiteId()
    {
        return Result();
    }

    public int get_TargetObjectDamage()
    {
        return Result();
    }

    public StaminaData get_UseStamina()
    {
        return Result();
    }

    private void set_HarvestObjectModel(HarvestObjectModel value)
    {
        TailCall(Unresolved);
    }

    private void set_IsLastAttack(bool value)
    {
        return;
    }

    private void set_MasterMysekaiTool(MasterMysekaiTool value)
    {
        TailCall(Unresolved);
    }

    private void set_SiteId(int value)
    {
        return;
    }

    private void set_TargetObjectDamage(int value)
    {
        return;
    }

    private void set_UseStamina(StaminaData value)
    {
        return;
    }

}

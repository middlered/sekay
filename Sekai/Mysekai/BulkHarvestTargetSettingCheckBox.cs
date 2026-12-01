// Sekai.Mysekai.BulkHarvestTargetSettingCheckBox
namespace Sekai.Mysekai;

class BulkHarvestTargetSettingCheckBox
{
    public BulkHarvestTargetSettingCheckBox()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetVisible(bool isVisible)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterMysekaiSiteBulkHarvestTarget target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B6;

    B4:
        TailJumpIndirect(x3);

    B5:
        if (x0 != 0) goto B4;

    B6:
        UnresolvedCall();
    }

    public void SetupAsAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public void SetupAsSelectAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public bool get_Check()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_CheckDefaultValue()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MasterMysekaiSiteBulkHarvestTarget get_MysekaiSiteBulkHarvestTarget()
    {
        return Result();
    }

    public Action<bool> get_OnCheckValueChanged()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_Check(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B2:
        UnresolvedCall();
    }

    public void set_CheckDefaultValue(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCheckBox.set_CheckDefaultValue);

    B2:
        UnresolvedCall();
    }

    private void set_MysekaiSiteBulkHarvestTarget(MasterMysekaiSiteBulkHarvestTarget value)
    {
        TailCall(Unresolved);
    }

    public void set_OnCheckValueChanged(Action<bool> value)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

}

// Sekai.Core.VirtualLive.VirtualLiveController
namespace Sekai.Core.VirtualLive;

class VirtualLiveController
{
    static VirtualLiveController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected VirtualLiveController()
    {
        TailCall(Sekai.Core.BaseController..ctor);
    }

    protected void CheckBackKey()
    {
        UnityEngine.Input.GetKeyDown(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public int GetCurrencyCache(VirtualLiveCurrencyType currencyType)
    {
        // cmp w1, #1
        if (ArmCondition.GT) goto B4;
        if (w1 == 0) goto B8;
        // cmp w1, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B4:
        // cmp w1, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w1, #3
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B11;
        return Result();

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private MasterVirtualLiveVirtualItemOverrideCost GetOverrideCostMaster()
    {
        if (x8 == 0) goto B5;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B4;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnApplicationFocus(bool hasFocus)
    {
        return;
    }

    protected override void OnAwake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UsageHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B9;
        // cmp w10, #2
        if (ArmCondition.EQ) goto B15;
        if (x9 == 0) goto B15;
        goto B16;

    B15:

    B16:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveOverrideCostData>(/* … */);
        UnresolvedCall();
        UnityEngine.Screen.set_sleepTimeout(/* … */);
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    protected virtual void OnDisconnectExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SceneManager.RequestScene);

    B7:
        UnresolvedCall();
    }

    protected virtual void OnErrorExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SceneManager.RequestScene);

    B4:
        UnresolvedCall();
    }

    protected void ShowModuleMaintenanceDialog(APICoreParam param)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        if (x8 == 0) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        goto B10;

    B8:
        if (x8 == 0) goto B22;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B16;
        if (x23 == 0) goto B17;

    B14:
        if (x20 != 0) goto B20;
        goto B22;

    B16:
        UnresolvedCall();
        if (x23 != 0) goto B14;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B20:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.Common1ButtonDialog.SetMessageBodyText);

    B22:
        UnresolvedCall();
    }

    public bool TryGetConsumedResourceType(VirtualLiveCurrencyType currencyType, out ResourceType resourceType)
    {
        // cmp w1, #3
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveOverrideCostData.TryGetConsumedResourceType);

    B3:
        Extensions.VirtualLiveCurrencyTypeExtensions.ToResourceType(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public VirtualLiveAPIManager get_API()
    {
        return Result();
    }

    public AvatarManager get_Avatar()
    {
        return Result();
    }

    public VirtualLiveBootData get_BootData()
    {
        return Result();
    }

    public virtual long get_CurrentLiveElapsedTime()
    {
        return Result();
    }

    public int get_FreeJewelCache()
    {
        return Result();
    }

    public BaseFrontView get_FrontView()
    {
        return Result();
    }

    public LockOnModule get_LockOnModule()
    {
        return Result();
    }

    public VirtualLiveLogManager get_LogManager()
    {
        return Result();
    }

    public VirtualLiveCheerMessageCanvas get_MessageCanvas()
    {
        return Result();
    }

    public virtual IMultiplayLive get_MultiplayController()
    {
        return Result();
    }

    public VirtualLiveOverrideCostData get_OverrideCost()
    {
        return Result();
    }

    public int get_PaidJewelCache()
    {
        return Result();
    }

    public virtual IPlayerManager get_PlayerManager()
    {
        return Result();
    }

    public virtual IStageManager get_Stage()
    {
        return Result();
    }

    public long get_StartTimeMs()
    {
        return Result();
    }

    public UsageHistoryData get_UsageHistory()
    {
        return Result();
    }

    public int get_VirtualCoinCache()
    {
        return Result();
    }

    public VirtualLiveCameraManager get_VirtualLiveCameraManager()
    {
        return Result();
    }

    public ScreenLayerVirtualLiveFrontView get_VirtualLiveFrontView()
    {
        return Result();
    }

    public virtual IVLResourceManager get_VlResource()
    {
        return Result();
    }

    protected void set_API(VirtualLiveAPIManager value)
    {
        TailCall(Unresolved);
    }

    protected void set_Avatar(AvatarManager value)
    {
        TailCall(Unresolved);
    }

    private void set_BootData(VirtualLiveBootData value)
    {
        TailCall(Unresolved);
    }

    public void set_FreeJewelCache(int value)
    {
        return;
    }

    protected void set_FrontView(BaseFrontView value)
    {
        TailCall(Unresolved);
    }

    protected void set_LockOnModule(LockOnModule value)
    {
        TailCall(Unresolved);
    }

    protected void set_LogManager(VirtualLiveLogManager value)
    {
        TailCall(Unresolved);
    }

    protected void set_MessageCanvas(VirtualLiveCheerMessageCanvas value)
    {
        TailCall(Unresolved);
    }

    protected virtual void set_MultiplayController(IMultiplayLive value)
    {
        TailCall(Unresolved);
    }

    private void set_OverrideCost(VirtualLiveOverrideCostData value)
    {
        TailCall(Unresolved);
    }

    public void set_PaidJewelCache(int value)
    {
        return;
    }

    public void set_StartTimeMs(long value)
    {
        return;
    }

    private void set_UsageHistory(UsageHistoryData value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualCoinCache(int value)
    {
        return;
    }

    protected void set_VirtualLiveCameraManager(VirtualLiveCameraManager value)
    {
        TailCall(Unresolved);
    }

    protected void set_VirtualLiveFrontView(ScreenLayerVirtualLiveFrontView value)
    {
        TailCall(Unresolved);
    }

}

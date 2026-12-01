// Sekai.MissionDetailDialog
namespace Sekai;

class MissionDetailDialog
{
    public MissionDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    public void SetTransition(EventMissionType missionType)
    {
        // Generated implementations: 3, 480 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w20, #9
        if (ArmCondition.HI) goto B19;
        // tst w9, w10
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B20;
        CallIndirect(x9);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B23:
        // cmp w20, #5
        if (ArmCondition.EQ) goto B15;
        // cmp w20, #6
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        goto B8;

    B15:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        goto B8;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void SetTransitionType(MenuScreenType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(EventMissionType missionType, int progress, int requirement1, int requirement2, string sentence, MasterMissionReward[] rewards, bool showsTransitionButton = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w25, w24
        // cmp w25, #0
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x24 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x28 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B44;

    B42:

    B43:

    B9:
        // cmp w26, w8
        if (ArmCondition.GE) goto B25;

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B9;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        if (x27 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;

    B18:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x25 == 0) goto B39;
        CallIndirect(x9);
        // cmp x28, x8
        if (ArmCondition.LT) goto B18;
        goto B42;

    B22:
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        goto B9;

    B25:
        if (w8 == 0) goto B27;
        MissionDetailDialog.SetTransition(/* … */);

    B27:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        goto B38;

    B31:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;

    B38:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B39:
        UnresolvedCall();
    }

    public Action<MenuScreenType> get_OnPreTransitionMethod()
    {
        return Result();
    }

    public void set_OnPreTransitionMethod(Action<MenuScreenType> value)
    {
        TailCall(Unresolved);
    }

}

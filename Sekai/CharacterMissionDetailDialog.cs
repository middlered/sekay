// Sekai.CharacterMissionDetailDialog
namespace Sekai;

class CharacterMissionDetailDialog
{
    public CharacterMissionDetailDialog()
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

    public void SetTransition()
    {
        // Generated implementations: 8, 1948 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B45;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0xd
        if (ArmCondition.LE) goto B76;
        // cmp w8, #0x13
        if (ArmCondition.GT) goto B78;
        // cmp w9, #2
        if (ArmCondition.LO) goto B24;
        // cmp w8, #2
        if (ArmCondition.HS) goto B43;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        goto B41;

    B76:
        // cmp w8, #9
        if (ArmCondition.GT) goto B81;
        // cmp w8, #2
        if (ArmCondition.LO) goto B62;
        // cmp w8, #2
        if (ArmCondition.HS) goto B43;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        goto B41;

    B78:
        // cmp w9, #3
        if (ArmCondition.HS) goto B82;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        if (w8 == 0) goto B83;
        if (x20 != 0) goto B42;
        goto B34;

    B81:
        // cmp w9, #2
        if (ArmCondition.LO) goto B71;
        // cmp w8, #0xc
        if (ArmCondition.NE) goto B43;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        goto B41;

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        goto B41;

    B24:
        FacilityUtility.CheckReleased(/* … */);
        if (w0 == 0) goto B43;
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        goto B41;

    B82:
        // cmp w8, #0x17
        if (ArmCondition.NE) goto B43;

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();

    B41:
        CallConstructor<System.Action>(/* … */);

    B42:
        UnresolvedCall();

    B43:
        return;

    B83:
        UnresolvedCall();
        if (x20 != 0) goto B42;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B42;

    B44:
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
        // cmp w19, #0xd2
        if (ArmCondition.EQ) goto B6;
        // cmp w19, #2
        if (ArmCondition.NE) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ChangeUIScreen(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveAchieveCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CharacterMissionCell.ViewData>(/* … */);
        if (x20 == 0) goto B8;
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentCharacterMissionType;
        if (x21 == 0) goto B8;
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentMasterCharacterMission;
        UnresolvedCall();
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentUserCharacterMission;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.NextMissionSeq;
        goto B7;

    B6:

    B7:
        _ = CharacterArchive.CharacterArchiveAchieveCell.ViewData.CurrentMasterCharacterMission;
        CharacterArchiveMissionUtility.GetNearestParameterGroupIfExMission(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        TailCall(Sekai.CharacterMissionDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void Setup(CharacterMissionCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B5;

    B5:
        if (x9 == 0) goto B29;
        // cmp w8, w2
        // cmp w8, #0
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B29;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        PaletteUtility.GetColor(/* … */);
        if (x22 == 0) goto B29;
        goto B33;

    B32:
        // cmp w22, w9
        // tst w8, w9
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B29;

    B33:
        CallIndirect(x9);
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        if (x22 == 0) goto B29;
        CallIndirect(x9);
        if (x8 == 0) goto B29;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B29;
        CharacterRank.Mission.MissionRewardHeaderCell.Setup(/* … */);
        CharacterMissionDetailDialog.SetTransition(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        goto B28;

    B21:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;

    B28:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public Action<MenuScreenType> get_OnPreTransitionMethod()
    {
        return Result();
    }

    public CharacterMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    public void set_OnPreTransitionMethod(Action<MenuScreenType> value)
    {
        TailCall(Unresolved);
    }

    private void set_viewData(CharacterMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}

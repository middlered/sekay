// Sekai.ChangeVocalCell
namespace Sekai;

class ChangeVocalCell
{
    public ChangeVocalCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private string ConvertNamesTextToMultiLineText(string namesStr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UI.CustomTextMesh.FontSize;
        if (x0 == 0) goto B11;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s2
        if (ArmCondition.LS) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.MusicUtility.ConvertNamesTextToMultiLineText);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private Action CreateTransitionCallback()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterMusicVocalModel.Id;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnClickLock(MasterReleaseCondition releaseCondition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B7;
        ChangeVocalCell.CreateTransitionCallback(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B7:
        UnresolvedCall();
    }

    public void Setup(ChangeVocalCell.ViewData viewData)
    {
        // Generated implementations: 2, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x8 != 0) goto B6;
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.SpecialSeasonId;
        // cmp w0, #0
        if (ArmCondition.LE) goto B14;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B23;

    B9:
        _ = MasterMusicVocalModel.Caption;
        if (x21 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        MusicUtility.GetVocalOrHyphenText(/* … */);
        ChangeVocalCell.ConvertNamesTextToMultiLineText(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = MasterMusicVocalModel.ReleaseConditionId;
        if (x22 == 0) goto B23;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B9;

    B23:
        UnresolvedCall();
    }

    public void UpdateCharacterIconPage()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        // cmp w9, w8
        // cmp w9, #0
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (ArmCondition.LE) goto B23;
        if (x0 == 0) goto B24;
        goto B16;

    B14:
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        // cmn w26, w22
        if (ArmCondition.EQ) goto B27;

    B16:
        // cmp w22, w8
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w9, w8
        if (ArmCondition.HS) goto B37;
        if (x0 == 0) goto B36;
        _ = MasterMusicVocalCharacterModel.CharacterId;
        if (x23 == 0) goto B36;
        UIPartsCharacterIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B14;
        goto B36;

    B23:
        goto B27;

    B24:

    B25:
        // cmp w1, w8
        if (ArmCondition.LT) goto B35;
        // cmp w20, w1
        if (ArmCondition.NE) goto B25;

    B27:
        // cmp w20, w8
        if (ArmCondition.GE) goto B34;

    B29:
        // cmp w20, w8
        if (ArmCondition.GE) goto B34;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B29;

    B34:
        return;

    B35:
        if (x0 != 0) goto B38;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public bool get_IsOn()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action<ChangeVocalCell> get_OnClick()
    {
        return Result();
    }

    public Action<int> get_OnTransition()
    {
        return Result();
    }

    public void set_IsOn(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B5:
        UnresolvedCall();
    }

    public void set_OnClick(Action<ChangeVocalCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnTransition(Action<int> value)
    {
        TailCall(Unresolved);
    }

}

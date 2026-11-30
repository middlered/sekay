// Sekai.CharacterArchive.Voice.Live.CharacterArchiveVoicePageLiveCell
namespace Sekai.CharacterArchive.Voice.Live;

class CharacterArchiveVoicePageLiveCell
{
    public CharacterArchiveVoicePageLiveCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearViewData()
    {
        TailCall(Unresolved);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void SetViewData(VoicePageLiveCellViewData viewData)
    {
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CharacterArchive.Voice.VoicePageCellTagView.SetTag(/* … */);
        if (x22 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = MasterCharacterArchiveVoiceModel.GameCharacterId;
        if (x21 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        ColorUtility.GetCharacterColor(/* … */);
        if (x23 != 0) goto B12;
        goto B16;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        ColorUtility.GetCharacterColor(/* … */);
        if (x23 == 0) goto B16;

    B12:
        CallIndirect(x9);
        CharacterArchive.Voice.CharacterArchiveVoiceCellCommonBackground.InitializeUnitIcon(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.CharacterArchive.Voice.Live.CharacterArchiveVoicePageLiveCell.SetupView);

    B16:
        UnresolvedCall();
    }

    private void SetupView()
    {
        // Generated implementations: 1, 180 bytes total.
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
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B11:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B17;
        goto B62;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B62;

    B17:
        if (x8 == 0) goto B62;
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B24:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B49;
        goto B62;

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B34:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B38:
        if (w8 == 0) goto B46;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);
        return;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B62;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        TailJumpIndirect(x2);

    B62:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public CustomBookButton get_Button()
    {
        return Result();
    }

}

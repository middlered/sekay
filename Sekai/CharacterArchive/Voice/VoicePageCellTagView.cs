// Sekai.CharacterArchive.Voice.VoicePageCellTagView
namespace Sekai.CharacterArchive.Voice;

class VoicePageCellTagView
{
    public VoicePageCellTagView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetMultipleTags(IReadOnlyList<MasterCharacterArchiveVoiceTagModel> archiveVoiceTags)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B53;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B10;
        goto B53;

    B9:
        CallIndirect(x8);
        if (x8 == 0) goto B53;

    B10:
        // cmp w0, w8
        if (ArmCondition.LE) goto B16;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B39;

    B16:
        if (x9 == 0) goto B20;

    B17:

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B23;
        goto B48;

    B22:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B48;

    B23:
        if (x8 == 0) goto B53;
        // cmp w21, w9
        if (ArmCondition.HS) goto B54;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B32;
        goto B53;

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B32:
        _ = MasterCharacterArchiveVoiceTagModel.TagName;
        if (x22 == 0) goto B53;
        CharacterArchive.CharacterArchivePageCellTag.SetTag(/* … */);
        if (x8 == 0) goto B53;
        // cmp w21, w9
        if (ArmCondition.HS) goto B54;
        if (x0 == 0) goto B53;
        CharacterArchive.CharacterArchivePageCellTag.Show(/* … */);
        if (x9 != 0) goto B17;
        goto B20;

    B38:

    B39:
        CallIndirect(x8);
        UnresolvedCall();
        if (x8 == 0) goto B53;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B42:
        if (w8 == 0) goto B51;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CP.LogUtility.LogError(/* … */);

    B48:
        return;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    public void SetTag(IReadOnlyList<MasterCharacterArchiveVoiceTagModel> archiveVoiceTags)
    {
        // Generated implementations: 3, 84 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B22;

    B8:
        // cmp w0, #1
        if (ArmCondition.EQ) goto B24;
        if (w0 != 0) goto B30;
        if (x0 == 0) goto B57;
        CharacterArchive.CharacterArchivePageCellTag.Hide(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x1 != 0) goto B60;
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B17:
        if (x0 == 0) goto B57;
        CharacterArchive.CharacterArchivePageCellTag.Hide(/* … */);
        if (w8 == 0) goto B38;
        if (x20 != 0) goto B56;
        goto B39;

    B21:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B8;

    B22:
        if (x0 == 0) goto B57;
        CharacterArchive.CharacterArchivePageCellTag.Hide(/* … */);
        TailCall(Sekai.CharacterArchive.Voice.VoicePageCellTagView.SetMultipleTags);

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B47;
        goto B57;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B32:
        if (w8 == 0) goto B44;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);
        return;

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B56;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        goto B55;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B57;

    B47:
        _ = MasterCharacterArchiveVoiceTagModel.TagName;
        if (x21 == 0) goto B57;
        CharacterArchive.CharacterArchivePageCellTag.SetTag(/* … */);
        if (x0 == 0) goto B57;
        CharacterArchive.CharacterArchivePageCellTag.Show(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x20 != 0) goto B56;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);

    B55:
        UnresolvedCall();

    B56:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B57:
        UnresolvedCall();
    }

}

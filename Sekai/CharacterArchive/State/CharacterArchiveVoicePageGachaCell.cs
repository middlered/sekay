// Sekai.CharacterArchive.State.CharacterArchiveVoicePageGachaCell
namespace Sekai.CharacterArchive.State;

class CharacterArchiveVoicePageGachaCell
{
    public CharacterArchiveVoicePageGachaCell()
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
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void SetViewData(VoicePageGachaCellViewData viewData)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.CharacterArchive.State.CharacterArchiveVoicePageGachaCell.SetupView);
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
        if (x20 == 0) goto B60;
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
        goto B60;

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
        if (x8 == 0) goto B60;

    B17:
        if (x8 == 0) goto B60;
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B24:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B48;

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B33:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B37:
        if (w8 == 0) goto B45;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);
        return;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B47:

    B48:
        CallIndirect(x8);
        UnresolvedCall();
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B60;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        CallIndirect(x8);
        if (x19 != 0) goto B54;

    B60:
        UnresolvedCall();

    B61:

    B62:
        TailJumpIndirect(x2);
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

    public bool get_IsFinishedLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B9:
        return Result();

    B10:
        TailJumpIndirect(x2);
    }

}

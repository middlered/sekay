// Sekai.MultiRoomSelectCell
namespace Sekai;

class MultiRoomSelectCell
{
    public MultiRoomSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(MasterMultiLiveLobby master, Action<MasterMultiLiveLobby> onClickJoin)
    {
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
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x0 == 0) goto B62;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B63;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B64;
        CallIndirect(x9);
        ColorUtility.Create(/* … */);
        if (x20 == 0) goto B65;
        CallIndirect(x9);
        if (x0 == 0) goto B66;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        return;

    B15:
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B18:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x0 == 0) goto B68;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B69;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        ColorUtility.Create(/* … */);
        if (x21 == 0) goto B72;
        CallIndirect(x9);
        ColorUtility.Create(/* … */);
        if (x21 == 0) goto B74;
        CallIndirect(x9);
        if (x0 == 0) goto B75;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        DeckUtility.GetMainDeckTotalPower(/* … */);
        if (x0 == 0) goto B76;
        // cmp w21, w23
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w21, w23
        if (ArmCondition.GE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B79;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B84;

    B33:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (x22 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B36:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B39:
        // cmp w8, #2
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x19 == 0) goto B83;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B14;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B70;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B77;

    B45:
        if (w8 == 0) goto B71;
        UnresolvedCall();
        if (x20 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B78;

    B48:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B73;
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogError(/* … */);
        goto B14;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);
        goto B14;

    B61:
        UnresolvedCall();
        goto B124;

    B62:
        UnresolvedCall();
        goto B124;

    B63:
        UnresolvedCall();
        goto B124;

    B64:
        UnresolvedCall();
        goto B124;

    B65:
        UnresolvedCall();
        goto B124;

    B66:
        UnresolvedCall();
        goto B124;

    B67:
        UnresolvedCall();
        goto B124;

    B68:
        UnresolvedCall();
        goto B124;

    B69:
        UnresolvedCall();
        goto B124;

    B70:
        UnresolvedCall();
        goto B124;

    B71:
        UnresolvedCall();
        goto B124;

    B72:
        UnresolvedCall();
        goto B124;

    B73:
        UnresolvedCall();
        goto B124;

    B74:
        UnresolvedCall();
        goto B124;

    B75:
        UnresolvedCall();
        goto B124;

    B76:
        UnresolvedCall();
        goto B124;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        goto B124;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        goto B124;

    B79:
        UnresolvedCall();
        goto B124;

    B80:
        UnresolvedCall();
        goto B124;

    B81:
        UnresolvedCall();
        goto B124;

    B82:
        UnresolvedCall();
        goto B124;

    B83:
        UnresolvedCall();
        goto B124;

    B84:
        UnresolvedCall();
        UnresolvedCall();
        goto B124;

    B85:
        UnresolvedCall();
        UnresolvedCall();
        goto B124;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        goto B124;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;

    B118:
        // cmp w1, #1
        if (ArmCondition.NE) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B123;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B122;
        UnresolvedCall();

    B122:
        CP.LogUtility.LogException(/* … */);
        return;

    B123:
        UnresolvedCall();
        UnresolvedCall();

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
    }

}

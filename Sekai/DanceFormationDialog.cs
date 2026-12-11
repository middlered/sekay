// Sekai.DanceFormationDialog
namespace Sekai;

class DanceFormationDialog
{
    public DanceFormationDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    private MasterGameCharacter GetCharacter(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        goto B20;

    B7:
        UnresolvedCall();
        goto B20;
        goto B13;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetDeckIndex(int formationNumber)
    {
        if (x9 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        // cmp w10, w1
        if (ArmCondition.EQ) goto B6;
        // cmp w8, w0
        if (ArmCondition.NE) goto B3;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void OnChangeFormation(int formationNumber)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B24:
        if (x11 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.LT) goto B17;

    B27:
        // cmp w13, w12
        if (ArmCondition.EQ) goto B28;
        // cmp x11, x10
        if (ArmCondition.NE) goto B27;

    B28:

    B29:
        // cmp w14, w13
        if (ArmCondition.EQ) goto B19;
        // cmp x11, x12
        if (ArmCondition.NE) goto B29;
        goto B18;

    B17:

    B18:

    B19:
        // cmp w10, w9
        if (ArmCondition.HS) goto B23;
        // cmp w12, w9
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        TailCall(Sekai.DanceFormationDialog.UpdateFormationView);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void OnClickIcon(DanceFormationCharacterIcon icon)
    {
        UnresolvedCall();
        if (x0 == 0) goto B10;
        DanceFormationSelectBalloon.UpdateFormation(/* … */);
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        // cmp w10, #1
        if (ArmCondition.LT) goto B7;

    B5:
        // cmp w11, w8
        if (ArmCondition.EQ) goto B8;
        // cmp x10, x2
        if (ArmCondition.NE) goto B5;

    B7:

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.DanceFormationSelectBalloon.Open);

    B10:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        TailJumpIndirect(x2);
    }

    public void Setup(int musicId, DeckView.DeckData deckData, int[] formation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B100;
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
        UnresolvedCall();
        UnresolvedCall();

    B100:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x20 == 0) goto B24;
        if (x21 == 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B109;
        if (x11 == 0) goto B94;
        if (x10 == 0) goto B128;

    B106:
        // cmp w11, w12
        if (ArmCondition.EQ) goto B129;
        if (x14 == 0) goto B94;
        // cmp w12, w15
        if (ArmCondition.HS) goto B129;
        // cmp w8, w12
        if (ArmCondition.NE) goto B106;

    B109:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B94;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B110;

    B19:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B72;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B73;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B24:
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B66;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B67;
        goto B68;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B110:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LT) goto B56;
        if (x20 == 0) goto B95;

    B113:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B125;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B94;
        _ = UnityEngine.GameObject.transform;
        if (x21 == 0) goto B94;
        _ = UnityEngine.Transform.localPosition;
        if (x23 == 0) goto B94;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x10 == 0) goto B94;
        // cmp w11, #1
        if (ArmCondition.LT) goto B44;

    B42:
        // cmp w12, w9
        if (ArmCondition.EQ) goto B46;
        // cmp x11, x8
        if (ArmCondition.NE) goto B42;

    B44:
        if (x8 != 0) goto B119;
        goto B94;

    B46:
        if (x8 == 0) goto B94;

    B119:
        // cmp x24, x9
        if (ArmCondition.HS) goto B129;
        DanceFormationDialog.GetCharacter(/* … */);
        if (x0 == 0) goto B50;
        goto B120;

    B50:

    B120:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B94;
        DanceFormationCharacterIcon.Setup(/* … */);
        if (x8 == 0) goto B94;
        // cmp x24, x9
        if (ArmCondition.HS) goto B129;
        DanceFormationCharacterIcon.set_CardId(/* … */);
        if (x0 == 0) goto B94;
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.LT) goto B113;

    B56:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B94;
        if (x20 == 0) goto B89;
        goto B61;

    B59:

    B60:
        UnresolvedCall();
        if (x8 == 0) goto B94;

    B61:
        // cmp x22, x9
        if (ArmCondition.GE) goto B127;
        DanceFormationDialog.GetCharacter(/* … */);
        if (x0 != 0) goto B59;
        goto B60;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B65:
        if (w8 == 0) goto B27;

    B66:
        if ((w8 & (1UL << 0)) != 0) goto B68;

    B67:
        UnresolvedCall();

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        CP.LogUtility.LogError(/* … */);
        TailJumpIndirect(x2);

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B72:
        if (w8 == 0) goto B22;

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        goto B126;

    B125:
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B94;
        if (x0 == 0) goto B81;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B81:
        if (w8 == 0) goto B129;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B84;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B84:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B129;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B126:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        goto B92;

    B89:
        // cmp w9, #1
        if (ArmCondition.GE) goto B99;

    B127:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B94;
        DanceFormationSelectBalloon.Initialize(/* … */);

    B92:
        return;

    B128:
        if (w11 != 0) goto B130;

    B129:
        UnresolvedCall();

    B130:

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();

    B98:
        UnresolvedCall();
        UnresolvedCall();

    B99:
        DanceFormationDialog.GetCharacter(/* … */);
        UnresolvedCall();
    }

    private void UpdateFormationView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B20;
        if (x9 == 0) goto B19;
        // cmp w10, #1
        if (ArmCondition.LT) goto B10;

    B8:
        // cmp w11, w20
        if (ArmCondition.EQ) goto B12;
        // cmp x10, x8
        if (ArmCondition.NE) goto B8;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B13;
        goto B19;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;

    B13:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        // cmp x23, x9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B19;
        DanceFormationCharacterIcon.set_CardId(/* … */);
        if (x0 != 0) goto B4;

    B19:
        UnresolvedCall();

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public int[] get_EditFormations()
    {
        return Result();
    }

}

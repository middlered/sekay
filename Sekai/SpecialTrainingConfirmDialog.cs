// Sekai.SpecialTrainingConfirmDialog
namespace Sekai;

class SpecialTrainingConfirmDialog
{
    public SpecialTrainingConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private IEnumerator LoadAssets(CardThumbnailViewDataBase data)
    {
        // Generated implementations: 6, 876 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<PutUserCardSpecialTrainingAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishPutUserCardSpecialTrainingAPI(APICore<UserCardSpecialTrainingRequest, SuiteUserCommonResponse> param)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public override void Open()
    {
        DialogBase.SyncLayerParentObject(/* … */);
        DialogBase.ToFront(/* … */);
        TailCall(Sekai.DialogBase.SetActiveBackground);
    }

    public void Setup(int cardId)
    {
        // Generated implementations: 2, 68 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B84;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        if (x8 == 0) goto B84;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x0 == 0) goto B84;
        UnresolvedCall();
        if (x20 == 0) goto B84;
        if (x0 == 0) goto B84;
        UnresolvedCall();
        if (x0 == 0) goto B84;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B84;
        UIPartsBalloon.set_Message(/* … */);
        if (x8 == 0) goto B84;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B84;
        CallIndirect(x9);
        if (x8 == 0) goto B84;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B84;
        CallIndirect(x9);
        if (x22 == 0) goto B84;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CardUtility.GetTotalPower(/* … */);
        CardUtility.GetSpecialTrainingAllBonus(/* … */);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B84;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B84;
        CallIndirect(x9);
        if (x9 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x22 == 0) goto B84;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B84;
        if (x22 == 0) goto B31;
        if (w8 == 0) goto B32;
        if (x23 == 0) goto B33;

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B36;
        goto B84;

    B31:
        goto B72;

    B32:
        UnresolvedCall();
        if (x23 != 0) goto B29;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B84;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B89;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if (x22 == 0) goto B87;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x22 == 0) goto B85;
        if (x0 == 0) goto B86;
        UserResourcePriceCell.Setup(/* … */);
        // cmp w8, #0
        if (x22 != 0) goto B44;

    B61:
        UnresolvedCall();
        goto B88;

    B62:
        if (x23 == 0) goto B70;

    B63:
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);

    B70:
        if (x22 != 0) goto B90;
        // tst w24, #0xff

    B72:
        if (x8 == 0) goto B84;
        if (x9 == 0) goto B84;
        if (x10 == 0) goto B84;
        // cmp w9, w10
        if (ArmCondition.GE) goto B79;
        if (x0 == 0) goto B84;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B84;

    B79:
        if (x8 == 0) goto B84;
        System.String.op_Equality(/* … */);
        if (x0 == 0) goto B84;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        goto B88;

    B86:
        UnresolvedCall();
        goto B88;

    B87:
        UnresolvedCall();

    B88:

    B89:
        goto B61;

    B90:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B63;
        goto B70;

    B101:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public SpecialTrainingCardInfo get_CardInfo()
    {
        return Result();
    }

    private void set_CardInfo(SpecialTrainingCardInfo value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}

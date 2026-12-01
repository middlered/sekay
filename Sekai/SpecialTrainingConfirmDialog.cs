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
        // Generated implementations: 6, 880 bytes total.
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
        if (x22 == 0) goto B6;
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
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B102;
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

    B102:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B84;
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
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B84;
        UIPartsBalloon.set_Message(/* … */);
        if (x8 == 0) goto B84;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B84;
        CallIndirect(x9);
        if (x8 == 0) goto B84;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B84;
        CallIndirect(x9);
        if (x21 == 0) goto B84;
        if (w9 != 0) goto B110;
        UnresolvedCall();

    B110:
        CardUtility.GetTotalPower(/* … */);
        CardUtility.GetSpecialTrainingAllBonus(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B84;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B84;
        CallIndirect(x9);
        if (x9 == 0) goto B84;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x21 == 0) goto B84;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B84;
        if (x21 == 0) goto B31;
        if (w8 == 0) goto B115;
        if (x22 == 0) goto B33;

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B116;
        goto B84;

    B31:
        goto B72;

    B115:
        UnresolvedCall();
        if (x22 != 0) goto B29;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B84;

    B116:
        if (x9 == 0) goto B117;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B122;
        if (ArmCondition.NE) goto B38;

    B117:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B123;

    B43:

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
        if ((w0 & (1UL << 0)) == 0) goto B121;
        if (x21 == 0) goto B87;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B119;

    B57:

    B119:
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B85;
        if (x0 == 0) goto B86;
        UserResourcePriceCell.Setup(/* … */);
        if (x21 != 0) goto B44;

    B61:
        UnresolvedCall();
        goto B88;

    B121:
        if (x22 == 0) goto B124;

    B63:
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B122:
        CallIndirect(x9);
        if (x0 != 0) goto B43;

    B123:
        goto B61;

    B68:

    B69:
        CallIndirect(x8);

    B124:
        if (x21 != 0) goto B90;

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

    B90:
        UnresolvedCall();
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B126;

    B126:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B63;
        goto B124;

    B128:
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

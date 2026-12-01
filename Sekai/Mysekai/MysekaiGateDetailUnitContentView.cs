// Sekai.Mysekai.MysekaiGateDetailUnitContentView
namespace Sekai.Mysekai;

class MysekaiGateDetailUnitContentView
{
    public MysekaiGateDetailUnitContentView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    public void Setup(MysekaiGateDetailDialogViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B18;
        UI.UITextureLoader.Load(/* … */);
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B18;
        UnitLogoLoader.Load(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B10:
        Mysekai.MysekaiGateDetailUnitContentView.SetupGateLevelText(/* … */);
        Mysekai.MysekaiGateDetailUnitContentView.SetupCharacterVisitCountRateCells(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B13:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCharacterVisitCountRateCells(MysekaiGateDetailDialogViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B18;
        // cmp w8, #1
        if (x19 == 0) goto B16;
        if (ArmCondition.LT) goto B17;
        goto B7;

    B6:
        Mysekai.MysekaiGateCharacterVisitCountRateCell.Setup(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B17;

    B7:
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        Mysekai.UIPartsMysekaiGateCharacterVisitCountIcon.Setup(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;
        goto B17;

    B16:
        if (ArmCondition.GE) goto B18;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupGateLevelText(MysekaiGateDetailDialogViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B7:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.GetFormat(/* … */);
        goto B12;

    B11:
        System.Int32.ToString(/* … */);

    B12:
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

}

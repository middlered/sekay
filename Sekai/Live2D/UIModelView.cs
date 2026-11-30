// Sekai.Live2D.UIModelView
namespace Sekai.Live2D;

class UIModelView
{
    public UIModelView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Live2D.Live2DModelView<object>..ctor);
    }

    public override void Destroy(bool isUnloadAB, bool immediate = false, bool destroyGameObject = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Live2D.Live2DModelView<object>.Destroy);
    }

    public void DestroyModelOnly(bool isUnloadAB, bool immediate = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B9;

    B7:

    B8:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B15;

    B9:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 != 0) goto B8;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B14:
        return;

    B15:
        if (x0 == 0) goto B17;
        Live2D.Live2DModel.Destroy(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    public void SetUp(int character2dId, string costumeType, ScenarioModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Live2D.Live2DModelView<object>.BindModel(/* … */);
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        TailCall(Sekai.Live2D.ScenarioModel.SetLipSyncPowKValue);

    B6:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live2D.Live2DModelView<object>.Start(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void UpdateLocalPosition()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B2:
        UnresolvedCall();
    }

    public int get_Character2dId()
    {
        return Result();
    }

    public string get_CostumeType()
    {
        return Result();
    }

    public Vector3 get_CurrentPosition()
    {
        return Result();
    }

}

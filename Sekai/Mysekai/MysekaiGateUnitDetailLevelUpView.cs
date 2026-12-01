// Sekai.Mysekai.MysekaiGateUnitDetailLevelUpView
namespace Sekai.Mysekai;

class MysekaiGateUnitDetailLevelUpView
{
    public MysekaiGateUnitDetailLevelUpView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MysekaiGateModel mysekaiGateModel, Action onLevelUp)
    {
        if (x1 == 0) goto B14;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B14;
        UIPartsBalloon.set_Enable(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B7:
        return;

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupLevelUpButton(MysekaiGateModel mysekaiGateModel, Action onLevelUp)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

}

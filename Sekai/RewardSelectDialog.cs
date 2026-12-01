// Sekai.RewardSelectDialog
namespace Sekai;

class RewardSelectDialog
{
    public RewardSelectDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Common1ButtonDialog.OnHardwareBackKeyProcess);
    }

    protected void SetupSetting(bool isItemSelectMode, int cellCount, DialogSize dialogSize = (DialogSize)1)
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, #0
        DialogSizeFitter.Setup(/* … */);
        if (x0 == 0) goto B10;
        // cmp w21, #0
        UnityEngine.UI.GridLayoutGroup.set_cellSize(/* … */);
        if (x0 == 0) goto B10;
        // cmp w21, #0
        UnityEngine.UI.GridLayoutGroup.set_spacing(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B10;
        // cmp w19, #8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w19, #8
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

}

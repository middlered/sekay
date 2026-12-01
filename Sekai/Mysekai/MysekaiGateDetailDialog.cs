// Sekai.Mysekai.MysekaiGateDetailDialog
namespace Sekai.Mysekai;

class MysekaiGateDetailDialog
{
    public MysekaiGateDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B13;
        Mysekai.MysekaiGateDetailUnitContentView.Dispose(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiGateDetailShuffleContentView.Dispose(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B13:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateDetailDialogViewDataModel viewDataModel)
    {
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B18;
        TailCall(Sekai.Mysekai.MysekaiGateDetailShuffleContentView.Setup);

    B7:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Mysekai.MysekaiGateDetailUnitContentView.Setup);

    B18:
        UnresolvedCall();
    }

}

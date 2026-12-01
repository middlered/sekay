// Sekai.Mysekai.FenceController
namespace Sekai.Mysekai;

class FenceController
{
    public FenceController(FenceConnectData connectData, FenceView view)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Connect()
    {
        if (x0 == 0) goto B22;
        Mysekai.FenceView.HideAll(/* … */);
        Mysekai.FenceController.<ConnectCenter>g__CanShowPole|5_0(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnectCenterUp(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnectRightUp(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnectLeftUp(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        Mysekai.FenceController.ConnectRight(/* … */);
        Mysekai.FenceController.ConnectLeft(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnectCenterDown(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnectRightDown(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchWing(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceConnectData.CanConnectLeftDown(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B22:
        UnresolvedCall();
    }

    private void ConnectCenter()
    {
        // Generated implementations: 1, 116 bytes total.
        Mysekai.FenceController.<ConnectCenter>g__CanShowPole|5_0(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B3:
        UnresolvedCall();
    }

    private void ConnectCenterDown()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnectCenterDown(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectCenterUp()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnectCenterUp(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectLeft()
    {
        if (x0 == 0) goto B10;
        Mysekai.FenceConnectData.CanConnectLeft(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B10;
        goto B27;

    B25:
        if (x0 == 0) goto B10;

    B27:
        Mysekai.FenceView.SwitchPole(/* … */);
        Mysekai.FenceController.ShowLeftShortWing(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B10:
        UnresolvedCall();
    }

    private void ConnectLeftDown()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnectLeftDown(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectLeftUp()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnectLeftUp(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectRight()
    {
        if (x0 == 0) goto B10;
        Mysekai.FenceConnectData.CanConnectRight(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B10;
        goto B27;

    B25:
        if (x0 == 0) goto B10;

    B27:
        Mysekai.FenceView.SwitchPole(/* … */);
        Mysekai.FenceController.ShowRightShortWing(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B10:
        UnresolvedCall();
    }

    private void ConnectRightDown()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnectRightDown(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private void ConnectRightUp()
    {
        if (x0 == 0) goto B4;
        Mysekai.FenceConnectData.CanConnectRightUp(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceView.SwitchPole(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceView.SwitchWing);

    B4:
        UnresolvedCall();
    }

    private bool ShowLeftShortWing()
    {
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectLeft(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectCenterUp(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectCenterDown(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectRight(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool ShowRightShortWing()
    {
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectRight(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectCenterUp(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectCenterDown(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B9;
        Mysekai.FenceConnectData.CanConnectLeft(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void UpdateConnectData()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FenceConnectData.Update);

    B6:
        UnresolvedCall();
    }

}

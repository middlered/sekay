// Sekai.MasterPanelMission
namespace Sekai;

class MasterPanelMission
{
    public MasterPanelMission()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsAmPmMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        // cmp w8, #0

    B5:
        return Result();

    B6:
        return Result();
    }

}

// Sekai.Mysekai.MysekaiGateInvitationUnitTabData
namespace Sekai.Mysekai;

class MysekaiGateInvitationUnitTabData
{
    public MysekaiGateInvitationUnitTabData(int index, UnitType unitType, string iconSpriteName)
    {
        CallConstructor<UI.GenericTabData>(/* … */);
        TailCall(Unresolved);
    }

    public string get_IconSpriteName()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

}

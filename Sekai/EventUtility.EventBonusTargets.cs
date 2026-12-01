// Sekai.EventUtility.EventBonusTargets
namespace Sekai;

class EventUtility.EventBonusTargets
{
    public EventBonusTargets(ValueTuple<int, UnitType>[] characters, CardAttributeType[] attributeTypes)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public IReadOnlyList<CardAttributeType> get_AttributeTypes()
    {
        return Result();
    }

    public IReadOnlyList<ValueTuple<int, UnitType>> get_Characters()
    {
        return Result();
    }

}

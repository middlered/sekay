// Sekai.Streaming.ShapeData
namespace Sekai.Streaming;

class ShapeData
{
    public ShapeData()
    {
        TailCall(System.Object..ctor);
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

}

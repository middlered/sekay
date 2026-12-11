// Sekai.Streaming.AuthoringToolFileUploadMessage
namespace Sekai.Streaming;

class AuthoringToolFileUploadMessage
{
    public AuthoringToolFileUploadMessage()
    {
        CallConstructor<Streaming.AuthoringToolMessageBase>(/* … */);
        return Result();
    }

    public bool Parse(SerializableBuffer buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        CP.Serialize.SerializableBuffer.ReadInt(/* … */);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();
        CP.Serialize.SerializableBuffer.Seek(/* … */);
        CP.Serialize.SerializableBuffer.ReadInt(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CP.Serialize.SerializableBuffer.CopyTo(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        goto B19;

    B6:
        UnresolvedCall();
        goto B19;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

}

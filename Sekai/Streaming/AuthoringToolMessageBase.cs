// Sekai.Streaming.AuthoringToolMessageBase
namespace Sekai.Streaming;

class AuthoringToolMessageBase
{
    public AuthoringToolMessageBase()
    {
        TailCall(System.Object..ctor);
    }

    public static AuthoringToolMessageBase ParseMessage(byte[] val)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<CP.Serialize.SerializableBuffer>(/* … */);
        if (x19 == 0) goto B7;
        CP.Serialize.SerializableBuffer.CopyFrom(/* … */);
        CP.Serialize.SerializableBuffer.Rewind(/* … */);
        CP.Serialize.SerializableBuffer.ReadInt(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<Streaming.AuthoringToolFileUploadMessage>(/* … */);
        if (x20 == 0) goto B7;
        Streaming.AuthoringToolFileUploadMessage.Parse(/* … */);
        // cmp w0, #0

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static AuthoringToolMessageBase ParseMessage(string val)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        System.String.IndexOf(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B10;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B10;
        System.String.Substring(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B10;
        goto B19;

    B10:
        return Result();

    B11:
        goto B19;

    B12:

    B19:
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

}

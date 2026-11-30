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
        CallConstructor<System.Object>(/* … */);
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
        if ((w0 & (1UL << 31)) != 0) goto B9;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B10;
        System.String.Substring(/* … */);
        // cmp w9, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B12;
        if (w9 != 0) goto B10;
        goto B13;

    B9:

    B10:
        return Result();

    B11:
        goto B13;

    B12:

    B13:
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

}

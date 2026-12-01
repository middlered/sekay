// Sekai.Streaming.StreamingLiveData.CharacterCostumeData
namespace Sekai.Streaming;

class StreamingLiveData.CharacterCostumeData
{
    public CharacterCostumeData()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsEqualsCostume(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w11, w10
        if (ArmCondition.LO) goto B17;
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.NE) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        TailCall(ImprovedLinq.SequenceEqual<__Il2CppFullySharedGenericType>);

    B17:
        return Result();
    }

}

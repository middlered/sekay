// Sekai.Streaming.ComplementInfoData
namespace Sekai.Streaming;

class ComplementInfoData
{
    static ComplementInfoData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B13;

    B7:
        if (x8 == 0) goto B6;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Streaming.Signature.AddSignature(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    public ComplementInfoData(CompressType compress = (CompressType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private T GetInformation<T>()
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        TailCall(Unresolved);

    B5:
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B6:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        goto B6;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B13;
        if (w1 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public override void Init()
    {
        Streaming.StreamingData.Init(/* … */);
        UnresolvedCall();
        Streaming.ComplementInfoData.SetInformation(/* … */);
        TailCall(Unresolved);
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadString(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        goto B6;

    B5:
        Streaming.ComplementInfoData.GetInformation<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        UnresolvedCall();
        Streaming.ComplementInfoData.SetInformation(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    private string SetInformation(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnityEngine.JsonUtility.ToJson(/* … */);
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        goto B5;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteString(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public ComplementInfoData.InformationType get_InfoType()
    {
        return Result();
    }

    private string get_InformationData()
    {
        return Result();
    }

    public object get_InformationObject()
    {
        return Result();
    }

    public override Signature get_Signature()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void set_InfoType(ComplementInfoData.InformationType value)
    {
        return;
    }

    private void set_InformationData(string value)
    {
        TailCall(Unresolved);
    }

    public void set_InformationObject(object value)
    {
        UnresolvedCall();
        Streaming.ComplementInfoData.SetInformation(/* … */);
        TailCall(Unresolved);
    }

}

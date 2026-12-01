// Sekai.StreamingLive.Live.PenlightTalk.PenlightTalkAggregationRequest
namespace Sekai.StreamingLive.Live.PenlightTalk;

class PenlightTalkAggregationRequest
{
    public PenlightTalkAggregationRequest(int penlightTalkId, string roomId, List<PenlightTalkAggregationRequestElement> requests)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B16;
        System.Text.StringBuilder.Append(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        CallIndirect(x9);
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}

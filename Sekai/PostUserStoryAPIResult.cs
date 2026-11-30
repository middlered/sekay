// Sekai.PostUserStoryAPIResult
namespace Sekai;

class PostUserStoryAPIResult
{
    public PostUserStoryAPIResult(APIResult apiResult)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B9;
        // cmp w8, #0x193
        if (ArmCondition.NE) goto B9;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private PostUserStoryAPIResult.ResultType GetAPIError(ClientErrorResponse clientErrorResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w8, #0x193
        if (ArmCondition.NE) goto B5;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B5:
        return Result();
    }

    public PostUserStoryAPIResult.ResultType get_Result()
    {
        return Result();
    }

}

using Discount.Grpc.Data;
using Discount.Grpc.Model;
using Grpc.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Services;

public class DiscountService(DiscountContext dbContext, ILogger<DiscountService> logger) : DiscountProtoService.DiscountProtoServiceBase
{
    public override async Task<CoupanModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        //Get discount from database
        var coupan = await dbContext.Coupans.FirstOrDefaultAsync(x => x.ProductName == request.ProductName);
        if (coupan is null)
            coupan = new Coupan { ProductName = "No Discount", Amount = 0, Description = "No Discount" };

        logger.LogInformation("Discount is retrived for ProductName : {productName}, Amount = {amount}", coupan.ProductName, coupan.Amount);

        var coupanMaodel = coupan.Adapt<CoupanModel>();
        return coupanMaodel;
    }

    public override async Task<CoupanModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        var coupan = request.Coupan.Adapt<Coupan>();
        if (coupan is null)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid request object"));

        dbContext.Coupans.Add(coupan);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Discount is successfully created. ProductName: {ProductName}", coupan.ProductName);

        var coupanModel = coupan.Adapt<CoupanModel>();
        return coupanModel;


    }

    public override async Task<CoupanModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        var coupan = request.Coupan.Adapt<Coupan>();
        if (coupan is null)
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid request object"));

        dbContext.Coupans.Update(coupan);
        await dbContext.SaveChangesAsync();
        logger.LogInformation("Discount is successfully updated. ProductName: {ProductName}", coupan.ProductName);

        var coupanModel = coupan.Adapt<CoupanModel>();
        return coupanModel;
    }

    public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        var coupan = await dbContext.Coupans.FirstOrDefaultAsync(x=> x.ProductName ==  request.ProductName);

        if (coupan is null)
            throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductName = {request.ProductName} is not found"));

        dbContext.Coupans.Remove(coupan);

        return new DeleteDiscountResponse { Success = true};
    }
}

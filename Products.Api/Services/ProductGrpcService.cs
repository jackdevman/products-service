using Grpc.Core;
using MediatR;
using Products.Api.Contracts;
using Products.Application;
using Products.Application.Commands.CreateProduct;
using Products.Application.Common;

namespace Products.Api.Services
{
    public class ProductGrpcService(ISender sender) : ProductService.ProductServiceBase
    {
        public override async Task<ProductResponse> CreateProduct(CreateProductRequest request, ServerCallContext context)
        {
            var command = new CreateProductCommand(request.ItemCode, request.Description, request.Condition, request.PriceCentavos / 100m, request.CostCentavos / 100m);

            var result = await sender.Send(command, context.CancellationToken);

            if (!result.IsSuccess) throw ToRpcException(result.Error);

            return ToResponse(result.Value);
        }

        private static RpcException ToRpcException(Error error)
        {
            var code = error.Type switch
            {
                ErrorType.NotFound => StatusCode.NotFound,
                ErrorType.Conflict => StatusCode.AlreadyExists,
                ErrorType.Validation => StatusCode.InvalidArgument,
                _ => StatusCode.Unknown
            };

            return new RpcException(new Status(code, error.Message));
        }

        private static ProductResponse ToResponse(ProductDto product) => new()
        {
            Id = product.Id,
            ItemCode = product.ItemCode,
            Description = product.Description,
            Condition = product.Condition,
            PriceCentavos = (long)(product.Price * 100),
            CostCentavos = (long)(product.Cost * 100),
            IsActive = product.IsActive
        };
    }
}

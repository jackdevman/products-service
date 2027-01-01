using MediatR;
using Products.Application.Common;

namespace Products.Application.Commands.CreateProduct
{
    public record CreateProductCommand(string ItemCode, string Description, string Condition, decimal Price, decimal Cost) : IRequest<Result<ProductDto>>;
}

using MediatR;
using Products.Application.Abstractions;
using Products.Application.Common;
using Products.Domain.Entities;

namespace Products.Application.Commands.CreateProduct
{
    public class CreateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork) : IRequestHandler<CreateProductCommand, Result<ProductDto>>
    {
        public async Task<Result<ProductDto>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            var product = Product.Create(command.ItemCode, command.Description, command.Condition, command.Price, command.Cost);

            if (await repository.ItemCodeExistsAsync(product.ItemCode, cancellationToken)) return Error.Conflict($"Item code '{product.ItemCode}' already exists.");

            repository.Add(product);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ProductDto.From(product);
        }
    }
}

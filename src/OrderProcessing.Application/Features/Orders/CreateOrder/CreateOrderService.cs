using OrderProcessing.Application.Abstractions.Persistence;
using OrderProcessing.Domain.Entities;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.Application.Features.Orders.CreateOrder;

public class CreateOrderService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderService(
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateOrderResponse> ExecuteAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CustomerId == Guid.Empty)
            throw new ArgumentException("Customer ID is required.");

        if (request.Items == null || request.Items.Count == 0)
            throw new ArgumentException("An order must contain at least one item.");

        if (request.Items.Any(item =>
            item.ProductId == Guid.Empty || item.Quantity <= 0))
        {
            throw new ArgumentException(
                "Each order item must have a valid product ID and quantity.");
        }

        // 1. Verify customer exists
        var customer = await _customerRepository.GetByIdAsync(
            request.CustomerId,
            cancellationToken);

        if (customer == null)
            throw new InvalidOperationException("Customer was not found.");

        // 2. Retrieve products
        var productIds = request.Items
            .Select(item => item.ProductId)
            .Distinct()
            .ToArray();

        var products = await _productRepository.GetByIdsAsync(
            productIds,
            cancellationToken);

        var productDictionary = products.ToDictionary(
            product => product.Id);

        // 3. Ensure every requested product exists
        foreach (var item in request.Items)
        {
            if (!productDictionary.ContainsKey(item.ProductId))
            {
                throw new InvalidOperationException(
                    $"Product {item.ProductId} was not found.");
            }
        }

        // 4. Create the order
        var order = new Order(customer.Id);

        foreach (var item in request.Items)
        {
            var product = productDictionary[item.ProductId];

            order.AddItem(product, item.Quantity);
        }

        // 5. Persist the order
        await _orderRepository.AddAsync(order, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 6. Return response
        return new CreateOrderResponse(
            order.Id,
            order.CustomerId,
            order.TotalAmount,
            order.Status,
            order.CreatedAtUtc
        );
    }
}
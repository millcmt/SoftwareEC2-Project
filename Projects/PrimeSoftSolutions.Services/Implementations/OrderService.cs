using PrimeSoftSolutions.Models;
using PrimeSoftSolutions.Repositories.Interfaces;
using PrimeSoftSolutions.Services.Interfaces;
using PrimeSoftSolutions.ViewModels;

namespace PrimeSoftSolutions.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<int> CreateOrderAsync(int userId, CheckoutViewModel model)
        {
            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                UserAccountId = userId,
                ShippingAddressId = model.SelectedShippingAddressId,
                PaymentMethodId = model.SelectedPaymentMethodId,
                Subtotal = model.Subtotal,
                TotalAmount = model.TotalAmount,
                OrderStatus = "Pending",
                CreatedAt = DateTime.Now
            };

            await _orderRepository.AddOrderAsync(order);
            await _orderRepository.SaveChangesAsync();

            var orderItems = model.CartItems.Select(item => new OrderItem
            {
                OrderId = order.Id,
                SoftwarePackageId = item.SoftwarePackageId,
                SoftwareName = item.SoftwareName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.LineTotal
            }).ToList();

            await _orderRepository.AddOrderItemsAsync(orderItems);
            await _orderRepository.SaveChangesAsync();

            return order.Id;
        }

        public async Task<Order?> GetOrderByIdAsync(int id, int userId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);

            if (order == null || order.UserAccountId != userId)
                return null;

            return order;
        }

        public async Task<List<Order>> GetCustomerOrdersAsync(int userId)
        {
            return await _orderRepository.GetOrdersByCustomerIdAsync(userId);
        }

        public async Task<OrderDetailsViewModel?> GetOrderDetailsAsync(int id, int userId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);

            if (order == null || order.UserAccountId != userId)
                return null;

            var items = await _orderRepository.GetOrderItemsAsync(id);

            return new OrderDetailsViewModel
            {
                Order = order,
                OrderItems = items
            };
        }

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}
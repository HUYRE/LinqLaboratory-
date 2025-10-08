using Microsoft.EntityFrameworkCore;
using LinqLaboratory.Data;
using LinqLaboratory.Models;
using LinqLaboratory.DTOs;
using LinqLaboratory.Repositories;

namespace LinqLaboratory.Services
{
    public class LinqExercisesService : ILinqExercisesService
    {
        private readonly IRepository<Client> _clientRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderDetail> _orderDetailRepository;

        public LinqExercisesService(
            IRepository<Client> clientRepository,
            IRepository<Product> productRepository,
            IRepository<Order> orderRepository,
            IRepository<OrderDetail> orderDetailRepository)
        {
            _clientRepository = clientRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
        }

        // Ejercicio 1: Obtener los Clientes que Tienen un Nombre Específico
        public async Task<IEnumerable<ClientDTO>> GetClientsByNameAsync(string name)
        {
            var clients = await _clientRepository.GetQueryable()
                .Where(c => c.ClientName.Contains(name))
                .Select(c => new ClientDTO
                {
                    ClientId = c.ClientId,
                    ClientName = c.ClientName,
                    Email = c.Email,
                    Phone = c.Phone
                })
                .ToListAsync();

            return clients;
        }

        // Ejercicio 2: Obtener los Productos con Precio Mayor a un Valor Específico
        public async Task<IEnumerable<ProductDTO>> GetProductsByPriceAsync(decimal minPrice)
        {
            var products = await _productRepository.GetQueryable()
                .Where(p => p.Price > minPrice)
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Price = p.Price
                })
                .ToListAsync();

            return products;
        }

        // Ejercicio 3: Obtener el Detalle de los Productos en una Orden
        public async Task<IEnumerable<OrderProductDTO>> GetOrderProductsAsync(int orderId)
        {
            var orderProducts = await _orderDetailRepository.GetQueryable()
                .Where(od => od.OrderId == orderId)
                .Include(od => od.Product)
                .Select(od => new OrderProductDTO
                {
                    ProductName = od.Product.ProductName,
                    Quantity = od.Quantity
                })
                .ToListAsync();

            return orderProducts;
        }

        // Ejercicio 4: Obtener la Cantidad Total de Productos por Orden
        public async Task<OrderTotalQuantityDTO> GetOrderTotalQuantityAsync(int orderId)
        {
            var totalQuantity = await _orderDetailRepository.GetQueryable()
                .Where(od => od.OrderId == orderId)
                .SumAsync(od => od.Quantity);

            return new OrderTotalQuantityDTO
            {
                OrderId = orderId,
                TotalQuantity = totalQuantity
            };
        }

        // Ejercicio 5: Obtener el Producto Más Caro
        public async Task<ProductDTO?> GetMostExpensiveProductAsync()
        {
            var product = await _productRepository.GetQueryable()
                .OrderByDescending(p => p.Price)
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Price = p.Price
                })
                .FirstOrDefaultAsync();

            return product;
        }

        // Ejercicio 6: Obtener Todos los Pedidos Realizados Después de una Fecha Específica
        public async Task<IEnumerable<OrderInfoDTO>> GetOrdersAfterDateAsync(DateTime date)
        {
            var orders = await _orderRepository.GetQueryable()
                .Where(o => o.OrderDate > date)
                .Include(o => o.Client)
                .Select(o => new OrderInfoDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    ClientName = o.Client.ClientName
                })
                .ToListAsync();

            return orders;
        }

        // Ejercicio 7: Obtener el Promedio de Precio de los Productos
        public async Task<AveragePriceDTO> GetAverageProductPriceAsync()
        {
            var hasProducts = await _productRepository.GetQueryable().AnyAsync();
            
            if (!hasProducts)
            {
                return new AveragePriceDTO { AveragePrice = 0 };
            }

            var averagePrice = await _productRepository.GetQueryable()
                .AverageAsync(p => p.Price);

            return new AveragePriceDTO
            {
                AveragePrice = Math.Round(averagePrice, 2)
            };
        }

        // Ejercicio 8: Obtener Todos los Productos que No Tienen Descripción
        public async Task<IEnumerable<ProductDTO>> GetProductsWithoutDescriptionAsync()
        {
            var products = await _productRepository.GetQueryable()
                .Where(p => string.IsNullOrEmpty(p.Description))
                .Select(p => new ProductDTO
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    Price = p.Price
                })
                .ToListAsync();

            return products;
        }

        // Ejercicio 9: Obtener el Cliente con Mayor Número de Pedidos
        public async Task<ClientOrderCountDTO?> GetClientWithMostOrdersAsync()
        {
            var clientWithMostOrders = await _orderRepository.GetQueryable()
                .GroupBy(o => o.ClientId)
                .Select(g => new
                {
                    ClientId = g.Key,
                    OrderCount = g.Count()
                })
                .OrderByDescending(x => x.OrderCount)
                .FirstOrDefaultAsync();

            if (clientWithMostOrders == null)
            {
                return null;
            }

            var client = await _clientRepository.GetByIdAsync(clientWithMostOrders.ClientId);

            return new ClientOrderCountDTO
            {
                ClientId = clientWithMostOrders.ClientId,
                ClientName = client?.ClientName ?? "Desconocido",
                OrderCount = clientWithMostOrders.OrderCount
            };
        }

        // Ejercicio 10: Obtener Todos los Pedidos y sus Detalles
        public async Task<IEnumerable<OrderDetailDTO>> GetAllOrdersWithDetailsAsync()
        {
            var ordersWithDetails = await _orderRepository.GetQueryable()
                .Include(o => o.Client)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Select(o => new OrderDetailDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    ClientName = o.Client.ClientName,
                    Products = o.OrderDetails.Select(od => new OrderProductDTO
                    {
                        ProductName = od.Product.ProductName,
                        Quantity = od.Quantity
                    }).ToList()
                })
                .ToListAsync();

            return ordersWithDetails;
        }

        // Ejercicio 11: Obtener Todos los Productos Vendidos por un Cliente Específico
        public async Task<IEnumerable<string>> GetProductsByClientAsync(int clientId)
        {
            var products = await _orderRepository.GetQueryable()
                .Where(o => o.ClientId == clientId)
                .SelectMany(o => o.OrderDetails)
                .Select(od => od.Product.ProductName)
                .Distinct()
                .ToListAsync();

            return products;
        }

        // Ejercicio 12: Obtener Todos los Clientes que Han Comprado un Producto Específico
        public async Task<IEnumerable<string>> GetClientsByProductAsync(int productId)
        {
            var clients = await _orderDetailRepository.GetQueryable()
                .Where(od => od.ProductId == productId)
                .Select(od => od.Order.Client.ClientName)
                .Distinct()
                .ToListAsync();

            return clients;
        }
    }
}
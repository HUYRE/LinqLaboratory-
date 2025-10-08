using Microsoft.AspNetCore.Mvc;
using LinqLaboratory.DTOs;
using LinqLaboratory.Services;

namespace LinqLaboratory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LinqExercisesController : ControllerBase
    {
        private readonly ILinqExercisesService _linqService;

        public LinqExercisesController(ILinqExercisesService linqService)
        {
            _linqService = linqService;
        }

        /// Ejercicio 1: Obtener los Clientes que Tienen un Nombre Específico
        [HttpGet("exercise1/clients-by-name")]
        public async Task<ActionResult<IEnumerable<ClientDTO>>> GetClientsByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("El nombre no puede estar vacío");
            }

            var clients = await _linqService.GetClientsByNameAsync(name);
            return Ok(clients);
        }

        /// Ejercicio 2: Obtener los Productos con Precio Mayor a un Valor Específico
        [HttpGet("exercise2/products-by-price")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProductsByPrice([FromQuery] decimal minPrice)
        {
            if (minPrice < 0)
            {
                return BadRequest("El precio mínimo no puede ser negativo");
            }

            var products = await _linqService.GetProductsByPriceAsync(minPrice);
            return Ok(products);
        }

        /// Ejercicio 3: Obtener el Detalle de los Productos en una Orden
        [HttpGet("exercise3/order-products/{orderId}")]
        public async Task<ActionResult<IEnumerable<OrderProductDTO>>> GetOrderProducts(int orderId)
        {
            var orderProducts = await _linqService.GetOrderProductsAsync(orderId);
            
            if (!orderProducts.Any())
            {
                return NotFound($"No se encontraron productos para la orden {orderId}");
            }

            return Ok(orderProducts);
        }

        /// Ejercicio 4: Obtener la Cantidad Total de Productos por Orden
        [HttpGet("exercise4/order-total-quantity/{orderId}")]
        public async Task<ActionResult<OrderTotalQuantityDTO>> GetOrderTotalQuantity(int orderId)
        {
            var result = await _linqService.GetOrderTotalQuantityAsync(orderId);
            return Ok(result);
        }

        
        /// Ejercicio 5: Obtener el Producto Más Caro
        [HttpGet("exercise5/most-expensive-product")]
        public async Task<ActionResult<ProductDTO>> GetMostExpensiveProduct()
        {
            var product = await _linqService.GetMostExpensiveProductAsync();

            if (product == null)
            {
                return NotFound("No se encontraron productos");
            }

            return Ok(product);
        }

        /// Ejercicio 6: Obtener Todos los Pedidos Realizados Después de una Fecha Específica
        [HttpGet("exercise6/orders-after-date")]
        public async Task<ActionResult<IEnumerable<OrderInfoDTO>>> GetOrdersAfterDate([FromQuery] DateTime date)
        {
            var orders = await _linqService.GetOrdersAfterDateAsync(date);
            return Ok(orders);
        }

        
        /// Ejercicio 7: Obtener el Promedio de Precio de los Productos
        [HttpGet("exercise7/average-product-price")]
        public async Task<ActionResult<AveragePriceDTO>> GetAverageProductPrice()
        {
            var result = await _linqService.GetAverageProductPriceAsync();
            return Ok(result);
        }

        /// Ejercicio 8: Obtener Todos los Productos que No Tienen Descripción
        [HttpGet("exercise8/products-without-description")]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetProductsWithoutDescription()
        {
            var products = await _linqService.GetProductsWithoutDescriptionAsync();
            return Ok(products);
        }

        /// Ejercicio 9: Obtener el Cliente con Mayor Número de Pedidos
        [HttpGet("exercise9/client-most-orders")]
        public async Task<ActionResult<ClientOrderCountDTO>> GetClientWithMostOrders()
        {
            var result = await _linqService.GetClientWithMostOrdersAsync();

            if (result == null)
            {
                return NotFound("No se encontraron órdenes");
            }

            return Ok(result);
        }

        /// Ejercicio 10: Obtener Todos los Pedidos y sus Detalles
        [HttpGet("exercise10/all-orders-with-details")]
        public async Task<ActionResult<IEnumerable<OrderDetailDTO>>> GetAllOrdersWithDetails()
        {
            var orders = await _linqService.GetAllOrdersWithDetailsAsync();
            return Ok(orders);
        }

        /// Ejercicio 11: Obtener Todos los Productos Vendidos por un Cliente Específico
        [HttpGet("exercise11/products-by-client/{clientId}")]
        public async Task<ActionResult<IEnumerable<string>>> GetProductsByClient(int clientId)
        {
            var products = await _linqService.GetProductsByClientAsync(clientId);

            if (!products.Any())
            {
                return NotFound($"No se encontraron productos para el cliente {clientId}");
            }

            return Ok(products);
        }

        /// Ejercicio 12: Obtener Todos los Clientes que Han Comprado un Producto Específico
        [HttpGet("exercise12/clients-by-product/{productId}")]
        public async Task<ActionResult<IEnumerable<string>>> GetClientsByProduct(int productId)
        {
            var clients = await _linqService.GetClientsByProductAsync(productId);

            if (!clients.Any())
            {
                return NotFound($"No se encontraron clientes que compraron el producto {productId}");
            }

            return Ok(clients);
        }
    }
}
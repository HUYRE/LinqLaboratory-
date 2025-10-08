using LinqLaboratory.DTOs;

namespace LinqLaboratory.Services
{
    public interface ILinqExercisesService
    {
        // Ejercicio 1
        Task<IEnumerable<ClientDTO>> GetClientsByNameAsync(string name);
        
        // Ejercicio 2
        Task<IEnumerable<ProductDTO>> GetProductsByPriceAsync(decimal minPrice);
        
        // Ejercicio 3
        Task<IEnumerable<OrderProductDTO>> GetOrderProductsAsync(int orderId);
        
        // Ejercicio 4
        Task<OrderTotalQuantityDTO> GetOrderTotalQuantityAsync(int orderId);
        
        // Ejercicio 5
        Task<ProductDTO?> GetMostExpensiveProductAsync();
        
        // Ejercicio 6
        Task<IEnumerable<OrderInfoDTO>> GetOrdersAfterDateAsync(DateTime date);
        
        // Ejercicio 7
        Task<AveragePriceDTO> GetAverageProductPriceAsync();
        
        // Ejercicio 8
        Task<IEnumerable<ProductDTO>> GetProductsWithoutDescriptionAsync();
        
        // Ejercicio 9
        Task<ClientOrderCountDTO?> GetClientWithMostOrdersAsync();
        
        // Ejercicio 10
        Task<IEnumerable<OrderDetailDTO>> GetAllOrdersWithDetailsAsync();
        
        // Ejercicio 11
        Task<IEnumerable<string>> GetProductsByClientAsync(int clientId);
        
        // Ejercicio 12
        Task<IEnumerable<string>> GetClientsByProductAsync(int productId);
    }
}
#nullable enable
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using FoodApp.Services;
using ModelContextProtocol.Server;

namespace FoodCatalogMcp
{
    public sealed record ReorderItem(int Id, string Name, int Stock, int MinStock, int ReorderQuantity);

    [McpServerToolType]
    internal class ReorderTools(IFoodCatalogService foodService, FoodTaskStore taskStore)
    {
        [McpServerTool(Name = "run_reorder_check")]
        [Description("Checks every dish of the food catalog against its minimum stock and returns the dishes that need reordering as a list of id, name, stock, minStock and reorderQuantity (minStock minus stock). Clients that support MCP Tasks get a task at once and see the progress as 'checked n of m items'; other clients wait for the list. Not for reading single dishes; use the get_* tools for that.")]
        public async Task<List<ReorderItem>> RunReorderCheck(CancellationToken cancellationToken = default)
        {
            var items = await foodService.GetAllFoodItemsAsync();
            var reorder = new List<ReorderItem>();
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item.InStock < item.MinStock)
                    reorder.Add(new ReorderItem(item.ID, item.Name, item.InStock, item.MinStock, item.MinStock - item.InStock));

                if (taskStore.CurrentTaskId is not null)
                {
                    taskStore.SetStatusMessage($"checked {i + 1} of {items.Count} items");
                    await Task.Delay(500, cancellationToken);
                }
            }
            return reorder;
        }
    }
}

#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FoodApp.Services;
using Microsoft.AspNetCore.Hosting;
using ModelContextProtocol.Extensions.Apps;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace FoodCatalogMcp
{
    [McpServerToolType]
    internal class DemandTools(IFoodCatalogService foodService, IWebHostEnvironment env)
    {
        private const string DeliveryKey = "delivery";
        private static readonly object Gate = new();
        private static readonly List<DemandRecord> Demands = new();
        private static readonly JsonSerializerOptions Camel = new(JsonSerializerDefaults.Web);

        private sealed record DemandLineRecord(int FoodId, string Name, int Quantity);

        private sealed record DemandRecord(string DemandId, DateTimeOffset SubmittedAt, IReadOnlyList<DemandLineRecord> Lines, int TotalItems, string? DeliveryDate);

        [McpServerTool(Name = "open_demand_form")]
        [McpAppUi(ResourceUri = "ui://food-catalog/demand-form.html", Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
        [McpMeta("openai/outputTemplate", "ui://food-catalog/demand-form.skybridge.html")]
        [Description("Opens the demand form: an interactive form listing every dish of the food catalog with a quantity field, so the user can enter how many portions of each dish are needed and submit the demand. Call this when the user wants to submit or enter a demand. Not for reading catalog data; use the get_* tools for that.")]
        public async Task<CallToolResult> OpenDemandForm()
        {
            var items = (await foodService.GetAllFoodItemsAsync())
                .Select(i => new { id = i.ID, name = i.Name, price = i.Price, inStock = i.InStock, minStock = i.MinStock })
                .ToList();
            var html = await DemandFormResource.ReadHtml(env);
            return new CallToolResult
            {
                Content =
                [
                    new TextContentBlock { Text = $"Demand form opened with {items.Count} dishes. Waiting for the user to enter quantities and submit." },
                    new EmbeddedResourceBlock { Resource = new TextResourceContents { Uri = "ui://food-catalog/demand-form.html", MimeType = McpApps.HtmlMimeType, Text = html } },
                    new ResourceLinkBlock { Uri = "ui://food-catalog/demand-form.html", Name = "demand-form", MimeType = McpApps.HtmlMimeType }
                ],
                StructuredContent = JsonSerializer.SerializeToElement(new { items }, Camel)
            };
        }

        [McpServerTool(Name = "submit_demand")]
        [Description("Records a demand: how many portions of which dishes are needed. foodIds and quantities are parallel arrays of the same length, the quantity at position n belongs to the food id at position n. Lines with a quantity of 0 or less are dropped. If a quantity is higher than the stock of that dish and the client supports elicitation, the user is asked for a delivery date and a confirmation first; without the confirmation nothing is booked. Returns the demand id and the recorded lines.")]
        public async Task<CallToolResult> SubmitDemand(
            McpServer server,
            RequestContext<CallToolRequestParams> context,
            [Description("Food item ids, e.g. [1, 6]. Same length and order as quantities.")] int[] foodIds,
            [Description("Requested portions per food id, e.g. [3, 2]. Same length and order as foodIds. Entries of 0 or less are ignored.")] int[] quantities)
        {
            var lines = new List<DemandLineRecord>();
            var shortages = new List<string>();
            for (var i = 0; i < foodIds.Length && i < quantities.Length; i++)
            {
                if (quantities[i] <= 0) continue;
                var item = await foodService.GetFoodItemByIdAsync(foodIds[i]);
                if (item is null) continue;
                lines.Add(new DemandLineRecord(item.ID, item.Name, quantities[i]));
                if (quantities[i] > item.InStock)
                    shortages.Add($"{item.Name}: {quantities[i]} requested, {item.InStock} in stock");
            }

            string? deliveryDate = null;
            if (shortages.Count > 0 && server.ClientCapabilities?.Elicitation?.Form is not null)
            {
                var form = BuildDeliveryForm(shortages);
                var answer = await AskAsync(server, context, form);
                var confirmed = answer.Action == "accept"
                    && answer.Content is not null
                    && answer.Content.TryGetValue("confirm", out var confirm)
                    && confirm.ValueKind == JsonValueKind.True;
                if (!confirmed)
                {
                    return new CallToolResult
                    {
                        Content = [new TextContentBlock { Text = "Nothing booked: the user did not confirm the delivery date for the dishes that are short on stock." }]
                    };
                }
                deliveryDate = answer.Content!.TryGetValue("deliveryDate", out var date) ? date.GetString() : null;
            }

            DemandRecord demand;
            lock (Gate)
            {
                demand = new DemandRecord($"D-{Demands.Count + 1:0000}", DateTimeOffset.UtcNow, lines, lines.Sum(l => l.Quantity), deliveryDate);
                Demands.Add(demand);
            }

            var summary = lines.Count == 0 ? "no items" : string.Join(", ", lines.Select(l => $"{l.Quantity} x {l.Name}"));
            return new CallToolResult
            {
                Content = [new TextContentBlock { Text = $"Demand {demand.DemandId} noted: {summary}{(deliveryDate is null ? string.Empty : $", delivery on {deliveryDate}")}." }],
                StructuredContent = JsonSerializer.SerializeToElement(demand, Camel)
            };
        }

        private static async Task<ElicitResult> AskAsync(McpServer server, RequestContext<CallToolRequestParams> context, ElicitRequestParams form)
        {
            if (context.Params?.InputResponses is { } responses && responses.TryGetValue(DeliveryKey, out var response))
                return response.Deserialize(InputResponse.ElicitResultJsonTypeInfo)!;

            if (server.IsMrtrSupported)
                throw new InputRequiredException(
                    new Dictionary<string, InputRequest> { [DeliveryKey] = InputRequest.ForElicitation(form) },
                    DeliveryKey);

            return await server.ElicitAsync(form);
        }

        private static ElicitRequestParams BuildDeliveryForm(List<string> shortages)
        {
            var schema = new ElicitRequestParams.RequestSchema();
            schema.Properties["deliveryDate"] = new ElicitRequestParams.StringSchema
            {
                Title = "Delivery date",
                Description = "Date the missing stock should be delivered (yyyy-MM-dd).",
                Format = "date"
            };
            schema.Properties["confirm"] = new ElicitRequestParams.BooleanSchema
            {
                Title = "Book the demand anyway",
                Default = false
            };
            schema.Required = ["deliveryDate", "confirm"];
            return new ElicitRequestParams
            {
                Message = "Not enough stock for this demand: " + string.Join("; ", shortages),
                RequestedSchema = schema
            };
        }
    }
}

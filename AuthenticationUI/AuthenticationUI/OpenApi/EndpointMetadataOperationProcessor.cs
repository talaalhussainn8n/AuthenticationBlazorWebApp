using Microsoft.AspNetCore.Http.Metadata;
using NSwag.Generation.AspNetCore;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace AuthenticationUI.OpenApi;

public sealed class EndpointMetadataOperationProcessor : IOperationProcessor
{
    public bool Process(OperationProcessorContext context)
    {
        if (context is not AspNetCoreOperationProcessorContext aspNetContext)
        {
            return true;
        }

        var endpointMetadata = aspNetContext.ApiDescription.ActionDescriptor.EndpointMetadata;
        var operation = context.OperationDescription.Operation;

        var summary = endpointMetadata.OfType<IEndpointSummaryMetadata>().FirstOrDefault()?.Summary;
        var description = endpointMetadata.OfType<IEndpointDescriptionMetadata>().FirstOrDefault()?.Description;

        if (!string.IsNullOrWhiteSpace(summary))
        {
            operation.Summary = summary;
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            operation.Description = description;
        }

        return true;
    }
}

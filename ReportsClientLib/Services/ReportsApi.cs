using IKP.Client.Reports.Models.Requests;
using IKP.Client.Reports.Models.Responses;
using IKP.Client.Api.Services;
using IKP.Client.Api.Models.Responses.Query;
using IKP.Client.Api.Models.Requests.Query;

namespace IKP.Client.Reports.Services;

/// <summary>
/// The report operations of the server.
/// </summary>
public sealed class ReportsApi(ApiClient client)
{
    /// <summary>
    /// Reads the definitions of the reports.
    /// </summary>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the definitions.</returns>
    public Task<PagedResponse<ReportDefinitionResponse>> GetDefinitionsAsync(UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<ReportDefinitionResponse>>("api/reports/definitions/query", request, cancellationToken);

    /// <summary>
    /// Reads the versions of the templates of the reports.
    /// </summary>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the versions.</returns>
    public Task<PagedResponse<ReportTemplateVersionResponse>> GetTemplatesAsync(UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<ReportTemplateVersionResponse>>("api/reports/templates/query", request, cancellationToken);

    /// <summary>
    /// Reads the parameters of the reports.
    /// </summary>
    /// <param name="request">The request of the query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The page of the parameters.</returns>
    public Task<PagedResponse<ReportParameterResponse>> GetParametersAsync(UniversalQueryRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<UniversalQueryRequest, PagedResponse<ReportParameterResponse>>("api/reports/parameters/query", request, cancellationToken);

    /// <summary>
    /// Generates a report and returns the record of the execution.
    /// </summary>
    /// <param name="request">The request of the generation.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The record of the execution.</returns>
    public Task<ReportExecutionResponse> GenerateAsync(GenerateReportRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<GenerateReportRequest, ReportExecutionResponse>("api/reports/executions", request, cancellationToken);

    /// <summary>
    /// Reads the record of one execution.
    /// </summary>
    /// <param name="executionId">The identifier of the execution.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The record of the execution.</returns>
    public Task<ReportExecutionResponse> GetExecutionAsync(Guid executionId, CancellationToken cancellationToken = default)
        => client.GetAsync<ReportExecutionResponse>($"api/reports/executions/{executionId}", cancellationToken);

    /// <summary>
    /// Registers an uploaded file as a new version of the template of a report.
    /// </summary>
    /// <param name="reportId">The identifier of the report.</param>
    /// <param name="request">The request of the registration.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered version of the template.</returns>
    public Task<ReportTemplateVersionResponse> CreateTemplateVersionAsync(Guid reportId, CreateReportTemplateVersionRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<CreateReportTemplateVersionRequest, ReportTemplateVersionResponse>($"api/reports/templates/{reportId}", request, cancellationToken);
}

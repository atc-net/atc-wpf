namespace Atc.Wpf.AppVersion.Azure.Tests;

/// <summary>
/// Answers Azure Storage blob requests from memory, behind the Azure SDK's HTTP pipeline, so the provider's real
/// requests are tested without a storage account.
/// </summary>
internal sealed class FakeBlobServer : HttpMessageHandler
{
    private readonly Dictionary<string, byte[]> blobs = new(StringComparer.Ordinal);
    private readonly List<string> requests = [];
    private readonly HttpClient httpClient;

    public FakeBlobServer()
    {
        httpClient = new HttpClient(this, disposeHandler: false);
    }

    public IReadOnlyList<string> Requests
    {
        get
        {
            lock (requests)
            {
                return requests.ToList();
            }
        }
    }

    /// <summary>
    /// Gets or sets the error code every request fails with, e.g. <c>ContainerNotFound</c>.
    /// </summary>
    public string? FailWith { get; set; }

    public void Add(
        string path,
        string content)
        => Add(path, Encoding.UTF8.GetBytes(content));

    public void Add(
        string path,
        byte[] content)
        => blobs[path] = content;

    public BlobContainerClient CreateContainer(
        string containerUri = "https://account.blob.core.windows.net/app-releases")
    {
        var options = new BlobClientOptions
        {
            Transport = new HttpClientTransport(httpClient),
        };
        options.Retry.MaxRetries = 0;

        return new BlobContainerClient(new Uri(containerUri), options);
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var path = Uri.UnescapeDataString(request.RequestUri!.AbsolutePath.TrimStart('/'));

        lock (requests)
        {
            requests.Add($"{request.Method} {path}");
        }

        if (FailWith is not null)
        {
            return Task.FromResult(CreateError(FailWith));
        }

        if (!blobs.TryGetValue(path, out var content))
        {
            return Task.FromResult(CreateError("BlobNotFound"));
        }

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(content),
        };
        response.Content.Headers.ContentLength = content.Length;
        response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        response.Content.Headers.LastModified = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
        response.Headers.ETag = new System.Net.Http.Headers.EntityTagHeaderValue("\"0x8DD0000000000\"");
        response.Headers.Add("x-ms-blob-type", "BlockBlob");
        response.Headers.Add("x-ms-request-id", Guid.NewGuid().ToString());
        response.Headers.Add("x-ms-version", "2025-01-05");
        return Task.FromResult(response);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            httpClient.Dispose();
        }

        base.Dispose(disposing);
    }

    private static HttpResponseMessage CreateError(string errorCode)
    {
        var response = new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            Content = new StringContent(
                $"<?xml version=\"1.0\" encoding=\"utf-8\"?><Error><Code>{errorCode}</Code><Message>Not found.</Message></Error>",
                Encoding.UTF8,
                "application/xml"),
        };
        response.Headers.Add("x-ms-error-code", errorCode);
        response.Headers.Add("x-ms-request-id", Guid.NewGuid().ToString());
        return response;
    }
}
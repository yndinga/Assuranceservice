using AssuranceService.Application.Common;
using AssuranceService.Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace AssuranceService.Application.Tests;

public class ReferentielInitialSyncHostedServiceTests
{
    [Fact]
    public async Task HostStartsWhileReferentielIsPendingAndStopCancelsSync()
    {
        using var handler = new PendingReferentielHandler();
        using var client = new HttpClient(handler);
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(x => x.CreateClient(ReferentielInitialSyncHostedService.HttpClientName))
            .Returns(client);

        using var host = new HostBuilder()
            .ConfigureServices(services =>
            {
                services.AddLogging();
                services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
                services.AddSingleton(factory.Object);
                services.AddSingleton<IOptions<ReferentielMessagingOptions>>(
                    Options.Create(new ReferentielMessagingOptions
                    {
                        InitialSyncOnStartup = true,
                        ReferentielServiceBaseUrl = "http://referentiel.test"
                    }));
                services.AddScoped(_ => Mock.Of<IReferentielSyncService>());
                services.AddHostedService<ReferentielInitialSyncHostedService>();
            })
            .Build();

        try
        {
            await host.StartAsync().WaitAsync(TimeSpan.FromSeconds(5));
            await handler.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));
            Assert.True(host.Services.GetRequiredService<IHostApplicationLifetime>()
                .ApplicationStarted.IsCancellationRequested);
            Assert.False(handler.Cancelled.Task.IsCompleted);
        }
        finally
        {
            await host.StopAsync().WaitAsync(TimeSpan.FromSeconds(5));
        }

        await handler.Cancelled.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    private sealed class PendingReferentielHandler : HttpMessageHandler
    {
        public TaskCompletionSource<bool> Started { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<bool> Cancelled { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Started.TrySetResult(true);
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return new HttpResponseMessage();
            }
            finally
            {
                Cancelled.TrySetResult(true);
            }
        }
    }
}

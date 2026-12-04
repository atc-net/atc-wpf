namespace Atc.Wpf.AppVersion;

/// <summary>
/// Registers the Atc.Wpf.AppVersion services in an <see cref="IServiceCollection"/>.
/// </summary>
public static class AppVersionServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="AppVersionOptions"/>, <see cref="IApplicationUpdateService"/> and
    /// <see cref="IAppVersionDialogService"/> as singletons. Call
    /// <see cref="IApplicationUpdateService.StartBackgroundChecks"/> once the main window is shown.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Sets the options, e.g. <c>o => o.UseGitHub("owner", "repository")</c>.</param>
    /// <returns>The service collection, for chaining.</returns>
    public static IServiceCollection AddAtcAppVersion(
        this IServiceCollection services,
        Action<AppVersionOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var options = new AppVersionOptions();
        configure(options);

        return AddServices(services, options);
    }

    /// <summary>
    /// Registers <see cref="AppVersionOptions"/>, <see cref="IApplicationUpdateService"/> and
    /// <see cref="IAppVersionDialogService"/> as singletons, with the options bound from a configuration section,
    /// e.g. <c>configuration.GetSection("AppVersion")</c>, then <paramref name="configure"/> for what does not come
    /// from configuration (such as <see cref="AppVersionOptions.Messenger"/>). Call
    /// <see cref="IApplicationUpdateService.StartBackgroundChecks"/> once the main window is shown.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration section with the options, e.g. <c>GitHub:Owner</c>, <c>CheckInterval</c>.</param>
    /// <param name="configure">Optionally sets more options after the section is bound; it wins over the section.</param>
    /// <returns>The service collection, for chaining.</returns>
    public static IServiceCollection AddAtcAppVersion(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<AppVersionOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var options = new AppVersionOptions();
        configuration.Bind(options);
        configure?.Invoke(options);

        return AddServices(services, options);
    }

    private static IServiceCollection AddServices(
        IServiceCollection services,
        AppVersionOptions options)
    {
        // Fill the provider and the About box's repository link from GitHub settings now, so options read
        // before the update service is created (e.g. for an About view) already have them.
        options.ApplyGitHubSettings();

        services.TryAddSingleton(options);
        services.TryAddSingleton(serviceProvider => new ApplicationUpdateService(
            serviceProvider.GetRequiredService<AppVersionOptions>(),
            serviceProvider.GetService<ILogger<ApplicationUpdateService>>()));
        services.TryAddSingleton<IApplicationUpdateService>(serviceProvider => serviceProvider.GetRequiredService<ApplicationUpdateService>());
        services.TryAddSingleton<IAppVersionDialogService>(serviceProvider => new AppVersionDialogService(
            serviceProvider.GetRequiredService<AppVersionOptions>(),
            serviceProvider.GetRequiredService<IApplicationUpdateService>()));

        return services;
    }
}
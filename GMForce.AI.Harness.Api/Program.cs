using GMForce.AI.Harness.Api;
using GMForce.Bricks;

new ApiRunner()
    .ConfigureServices(HarnessHost.ConfigureServices)
    .ConfigureContainer(HarnessHost.ConfigureContainer)
    .ConfigureApplication(HarnessHost.ConfigureApplication, HarnessHost.ProtectPage)
    .RunWith(new WebApplicationOptions { Args = args });

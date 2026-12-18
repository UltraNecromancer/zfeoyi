// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Xunit;

namespace Xrypt.Engine.Tests;

public class DllSearchPathTests
{
    [Fact]
    public void SystemDllsAreLookedForInTheSystemFolderOnly()
    {
        foreach (System.Reflection.Assembly assembly in new[] { typeof(Xrypt.Engine.Provisioning.ReleaseVerifier).Assembly })
        {
            var attribute = (System.Runtime.InteropServices.DefaultDllImportSearchPathsAttribute?)Attribute.GetCustomAttribute(
                assembly, typeof(System.Runtime.InteropServices.DefaultDllImportSearchPathsAttribute));
            Assert.NotNull(attribute);
            Assert.Equal(System.Runtime.InteropServices.DllImportSearchPath.System32, attribute!.Paths);
        }
    }
}

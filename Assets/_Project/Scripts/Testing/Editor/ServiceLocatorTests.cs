using NUnit.Framework;
using UnityEcosystem.Core.DI;

namespace UnityEcosystem.Tests
{
    public class ServiceLocatorTests
    {
        private interface IMockService { }
        private class MockService : IMockService { }

        private class InjectableTarget
        {
            [Inject] public IMockService Service;
        }

        [SetUp]
        public void Setup()
        {
            ServiceLocator.ResetGlobal();
        }

        [TearDown]
        public void TearDown()
        {
            ServiceLocator.ResetGlobal();
        }

        [Test]
        public void ServiceLocator_RegisterAndResolve_Succeeds()
        {
            // Arrange
            var service = new MockService();

            // Act
            ServiceLocator.Global.Register<IMockService>(service);
            var resolved = ServiceLocator.Global.Resolve<IMockService>();

            // Assert
            Assert.AreSame(service, resolved);
        }

        [Test]
        public void ServiceLocator_Inject_InjectsFieldSuccessfully()
        {
            // Arrange
            var service = new MockService();
            ServiceLocator.Global.Register<IMockService>(service);
            var target = new InjectableTarget();

            // Act
            ServiceLocator.Global.Inject(target);

            // Assert
            Assert.AreSame(service, target.Service);
        }
    }
}

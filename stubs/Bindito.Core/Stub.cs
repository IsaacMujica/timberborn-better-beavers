using System;

namespace Bindito.Core
{
    public interface IContainerDefinition { }

    public interface IExportAssignee { }

    public interface IScopeAssignee { IExportAssignee AsSingleton(); }

    public interface ISingleBindingBuilder<T> : IScopeAssignee where T : class { }

    public interface IConfigurator { void Configure(IContainerDefinition containerDefinition); }

    public abstract class Configurator : IConfigurator
    {
        public void Configure(IContainerDefinition containerDefinition) => throw new NotSupportedException();
        protected abstract void Configure();
        protected ISingleBindingBuilder<T> Bind<T>() where T : class => throw new NotSupportedException();
        protected void Install(IConfigurator configurator) => throw new NotSupportedException();
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class ContextAttribute : Attribute { public ContextAttribute(string contextName) { } }
}

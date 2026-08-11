using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Markup;

namespace Cloris.Extensions.WinUI.Hosting;

internal sealed partial class DependencyInjectionXamlType(IServiceProvider services, IXamlType inner) : IXamlType
{
    public IXamlType BaseType => inner.BaseType;

    public IXamlType BoxedType => inner.BoxedType;

    public IXamlMember ContentProperty => inner.ContentProperty;

    public string FullName => inner.FullName;

    public bool IsArray => inner.IsArray;

    public bool IsBindable => inner.IsBindable;

    public bool IsCollection => inner.IsCollection;

    public bool IsConstructible => true;

    public bool IsDictionary => inner.IsDictionary;

    public bool IsMarkupExtension => inner.IsMarkupExtension;

    public IXamlType ItemType => inner.ItemType;

    public IXamlType KeyType => inner.KeyType;

    public Type UnderlyingType => inner.UnderlyingType;

    public object ActivateInstance() => services.GetRequiredService(inner.UnderlyingType);

    public void AddToMap(object instance, object key, object value) => inner.AddToMap(instance, key, value);

    public void AddToVector(object instance, object value) => inner.AddToVector(instance, value);

    public object CreateFromString(string value) => inner.CreateFromString(value);

    public IXamlMember GetMember(string name) => inner.GetMember(name);

    public void RunInitializer() => inner.RunInitializer();
}

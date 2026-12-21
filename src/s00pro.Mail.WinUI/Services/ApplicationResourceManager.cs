using System.Linq;
using Microsoft.UI.Xaml;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.WinUI;

namespace s00pro.Services;

public class ApplicationResourceManager : IApplicationResourceManager<ResourceDictionary>
{
    public void AddResource(ResourceDictionary resource)
        => s00proApplication.Current.Resources.MergedDictionaries.Add(resource);
    public void RemoveResource(ResourceDictionary resource)
        => s00proApplication.Current.Resources.MergedDictionaries.Remove(resource);

    public bool ContainsResourceKey(string resourceKey)
        => s00proApplication.Current.Resources.ContainsKey(resourceKey);

    public ResourceDictionary GetLastResource()
        => s00proApplication.Current.Resources.MergedDictionaries.LastOrDefault()!;

    public void ReplaceResource(string resourceKey, object resource)
        => s00proApplication.Current.Resources[resourceKey] = resource;

    public TReturnType GetResource<TReturnType>(string resourceKey)
        => (TReturnType)s00proApplication.Current.Resources[resourceKey];
}

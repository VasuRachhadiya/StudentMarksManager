using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;

namespace StudentMarksManager.Services;

/// <summary>
/// Read-only DataProtection XML repository backed by an environment variable so stateless container
/// instances share the same antiforgery and TempData encryption keys without committing secrets to source control.
/// </summary>
public sealed class EnvironmentXmlRepository : IXmlRepository
{
    private readonly IReadOnlyList<XElement> _elements;

    public EnvironmentXmlRepository(string xmlPayload)
    {
        if (string.IsNullOrWhiteSpace(xmlPayload))
        {
            throw new ArgumentException("DataProtection XML payload cannot be empty.", nameof(xmlPayload));
        }

        var parsed = XElement.Parse(xmlPayload);
        _elements = string.Equals(parsed.Name.LocalName, "keys", StringComparison.OrdinalIgnoreCase)
            ? parsed.Elements("key").Select(e => new XElement(e)).ToList()
            : [parsed];

        if (_elements.Count == 0)
        {
            throw new InvalidOperationException("No <key> elements were found in DataProtection XML payload.");
        }
    }

    public IReadOnlyCollection<XElement> GetAllElements()
    {
        return _elements.Select(e => new XElement(e)).ToList();
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        // Keys are managed via environment configuration in stateless container deployments.
    }
}

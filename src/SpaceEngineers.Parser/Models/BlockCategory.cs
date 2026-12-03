using SpaceEngineers.Parser.Interfaces;
using System.Diagnostics;
using System.Xml.Serialization;

namespace SpaceEngineers.Parser.Models;

[XmlRoot("Category")]
[DebuggerDisplay("{Name,nq}")]
public class BlockCategory : IModel
{
    public string FileName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    [XmlArray]
    public ICollection<BlockCategoryItem> ItemIds { get; } = new List<BlockCategoryItem>();
}

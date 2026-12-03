using SpaceEngineers.Parser.Interfaces;
using System.Diagnostics;
using System.Xml.Serialization;

namespace SpaceEngineers.Parser.Models;

[DebuggerDisplay("{ItemId,nq}")]
public class BlockCategoryItem : IModel
{
    public string DisplayName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    [XmlText]
    public string ItemId { get; set; } = string.Empty;
}

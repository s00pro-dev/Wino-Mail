using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;

namespace Microsoft.Graph.Models;

/// <summary>
/// A folder containing pages of apps and web clips on the Home Screen.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosHomeScreenFolder : IosHomeScreenItem, IParsable
{
	/// <summary>Pages of Home Screen Layout Icons which must be applications or web clips. This collection can contain a maximum of 500 elements.</summary>
	public List<IosHomeScreenFolderPage>? Pages { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosHomeScreenFolder" /> and sets the default values.
	/// </summary>
	public IosHomeScreenFolder()
	{
		OdataType = "#microsoft.graph.iosHomeScreenFolder";
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosHomeScreenFolder" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public new static IosHomeScreenFolder CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosHomeScreenFolder();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public override IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>(base.GetFieldDeserializers()) { 
		{
			"pages",
			(IParseNode n) =>
			{
				IEnumerable<IosHomeScreenFolderPage> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosHomeScreenFolderPage>((ParsableFactory<IosHomeScreenFolderPage>)IosHomeScreenFolderPage.CreateFromDiscriminatorValue);
				Pages = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosHomeScreenFolderPage>(collectionOfObjectValues) : null);
			}
		} };
	}

	/// <summary>
	/// Serializes information the current object
	/// </summary>
	/// <param name="writer">Serialization writer to use to serialize this model</param>
	public override void Serialize(ISerializationWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.Serialize(writer);
		writer.WriteCollectionOfObjectValues<IosHomeScreenFolderPage>("pages", (IEnumerable<IosHomeScreenFolderPage>)Pages);
	}
}

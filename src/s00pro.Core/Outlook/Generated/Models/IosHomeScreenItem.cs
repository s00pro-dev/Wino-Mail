using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// Represents an item on the iOS Home Screen
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosHomeScreenItem : IAdditionalDataHolder, IBackedModel, IParsable
{
	/// <summary>Stores additional data not described in the OpenAPI description found when deserializing. Can be used for serialization as well.</summary>
	public IDictionary<string, object> AdditionalData { get; set; }

	/// <summary>Stores model information.</summary>
	public IBackingStore BackingStore { get; private set; }

	/// <summary>Name of the app</summary>
	public string? DisplayName { get; set; }

	/// <summary>The OdataType property</summary>
	public string? OdataType { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosHomeScreenItem" /> and sets the default values.
	/// </summary>
	public IosHomeScreenItem()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosHomeScreenItem" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static IosHomeScreenItem CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		IParseNode childNode = parseNode.GetChildNode("@odata.type");
		string text = ((childNode != null) ? childNode.GetStringValue() : null);
		if (!(text == "#microsoft.graph.iosHomeScreenApp"))
		{
			if (text == "#microsoft.graph.iosHomeScreenFolder")
			{
				return new IosHomeScreenFolder();
			}
			return new IosHomeScreenItem();
		}
		return new IosHomeScreenApp();
	}

	/// <summary>
	/// The deserialization information for the current model
	/// </summary>
	/// <returns>A IDictionary&lt;string, Action&lt;IParseNode&gt;&gt;</returns>
	public virtual IDictionary<string, Action<IParseNode>> GetFieldDeserializers()
	{
		return new Dictionary<string, Action<IParseNode>>
		{
			{
				"displayName",
				(IParseNode n) =>
				{
					DisplayName = n.GetStringValue();
				}
			},
			{
				"@odata.type",
				(IParseNode n) =>
				{
					OdataType = n.GetStringValue();
				}
			}
		};
	}

	/// <summary>
	/// Serializes information the current object
	/// </summary>
	/// <param name="writer">Serialization writer to use to serialize this model</param>
	public virtual void Serialize(ISerializationWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		writer.WriteStringValue("displayName", DisplayName);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteAdditionalData(AdditionalData);
	}
}

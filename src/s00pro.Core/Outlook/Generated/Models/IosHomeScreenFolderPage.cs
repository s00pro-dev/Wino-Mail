using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Extensions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// A page for a folder containing apps and web clips on the Home Screen.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class IosHomeScreenFolderPage : IAdditionalDataHolder, IBackedModel, IParsable
{
	/// <summary>Stores additional data not described in the OpenAPI description found when deserializing. Can be used for serialization as well.</summary>
	public IDictionary<string, object> AdditionalData { get; set; }

	/// <summary>A list of apps and web clips to appear on a page within a folder. This collection can contain a maximum of 500 elements.</summary>
	public List<IosHomeScreenApp>? Apps { get; set; }

	/// <summary>Stores model information.</summary>
	public IBackingStore BackingStore { get; private set; }

	/// <summary>Name of the folder page</summary>
	public string? DisplayName { get; set; }

	/// <summary>The OdataType property</summary>
	public string? OdataType { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.IosHomeScreenFolderPage" /> and sets the default values.
	/// </summary>
	public IosHomeScreenFolderPage()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.IosHomeScreenFolderPage" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static IosHomeScreenFolderPage CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new IosHomeScreenFolderPage();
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
				"apps",
				(IParseNode n) =>
				{
					IEnumerable<IosHomeScreenApp> collectionOfObjectValues = n.GetCollectionOfObjectValues<IosHomeScreenApp>((ParsableFactory<IosHomeScreenApp>)IosHomeScreenApp.CreateFromDiscriminatorValue);
					Apps = ((collectionOfObjectValues != null) ? IEnumerableExtensions.AsList<IosHomeScreenApp>(collectionOfObjectValues) : null);
				}
			},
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
		writer.WriteCollectionOfObjectValues<IosHomeScreenApp>("apps", (IEnumerable<IosHomeScreenApp>)Apps);
		writer.WriteStringValue("displayName", DisplayName);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteAdditionalData(AdditionalData);
	}
}

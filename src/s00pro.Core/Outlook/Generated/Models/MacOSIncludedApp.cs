using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Abstractions.Store;

namespace Microsoft.Graph.Models;

/// <summary>
/// Contains properties of an included .app in a MacOS app.
/// </summary>
[GeneratedCode("Kiota", "1.0.0")]
public class MacOSIncludedApp : IAdditionalDataHolder, IBackedModel, IParsable
{
	/// <summary>Stores additional data not described in the OpenAPI description found when deserializing. Can be used for serialization as well.</summary>
	public IDictionary<string, object> AdditionalData { get; set; }

	/// <summary>Stores model information.</summary>
	public IBackingStore BackingStore { get; private set; }

	/// <summary>The bundleId of the app. This maps to the CFBundleIdentifier in the app's bundle configuration.</summary>
	public string? BundleId { get; set; }

	/// <summary>The version of the app. This maps to the CFBundleShortVersion in the app's bundle configuration.</summary>
	public string? BundleVersion { get; set; }

	/// <summary>The OdataType property</summary>
	public string? OdataType { get; set; }

	/// <summary>
	/// Instantiates a new <see cref="T:Microsoft.Graph.Models.MacOSIncludedApp" /> and sets the default values.
	/// </summary>
	public MacOSIncludedApp()
	{
		BackingStore = BackingStoreFactorySingleton.Instance.CreateBackingStore();
		AdditionalData = new Dictionary<string, object>();
	}

	/// <summary>
	/// Creates a new instance of the appropriate class based on discriminator value
	/// </summary>
	/// <returns>A <see cref="T:Microsoft.Graph.Models.MacOSIncludedApp" /></returns>
	/// <param name="parseNode">The parse node to use to read the discriminator value and create the object</param>
	public static MacOSIncludedApp CreateFromDiscriminatorValue(IParseNode parseNode)
	{
		if (parseNode == null)
		{
			throw new ArgumentNullException("parseNode");
		}
		return new MacOSIncludedApp();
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
				"bundleId",
				(IParseNode n) =>
				{
					BundleId = n.GetStringValue();
				}
			},
			{
				"bundleVersion",
				(IParseNode n) =>
				{
					BundleVersion = n.GetStringValue();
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
		writer.WriteStringValue("bundleId", BundleId);
		writer.WriteStringValue("bundleVersion", BundleVersion);
		writer.WriteStringValue("@odata.type", OdataType);
		writer.WriteAdditionalData(AdditionalData);
	}
}
